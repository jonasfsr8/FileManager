# Processamento de arquivos em segundo plano

## Preparação

1. Abra o SQL Server e execute: `001_data_base`.
2. Execute `database/001_jobs_processing.sql` nesse banco. O script adiciona as colunas necessárias às tabelas existentes.
3. Confira a conexão em `FileManager.api/appsettings.json`.
4. Confira `Storage:Path` em `FileManager.Worker/appsettings.json`. O caminho padrão aponta para a pasta de arquivos da API.

## Executar localmente
Abra o Swagger na URL exibida pela API. Envie um arquivo em `POST /files` e consulte `GET /files/{id}` e `GET /files/{id}/jobs`. Também estão disponíveis `GET /jobs` e `GET /jobs/{id}`.

O upload registra o arquivo e seu Job na mesma transação do banco. O Worker calcula SHA-256 e grava o resultado em `Files.Sha256`. Arquivos anteriores à alteração não recebem Jobs automaticamente.

## Estados

| Valor | Arquivo | Job |
|---|---|---|
| 0 | Recebido | Pendente |
| 1 | Processando | Em execução |
| 2 | Processado | Concluído |
| 3 | Falha | Falhou |

O Worker consulta a fila a cada 5 segundos quando não há trabalho. Cada reserva dura 5 minutos e cada Job permite até 3 tentativas. Uma reserva expirada pode ser retomada por outro Worker. A gravação do resultado verifica a identificação da reserva.

## Configuração local

O Worker lê a conexão do `appsettings.json` da API durante o desenvolvimento. É possível definir `ConnectionStrings__SqlServer` no ambiente para sobrescrever a conexão. Em uma publicação separada, configure essa variável e `Storage__Path` com o caminho compartilhado dos arquivos.

O script SQL é incremental e não cria o banco nem as tabelas originais.
