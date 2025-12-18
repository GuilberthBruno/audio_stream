# AudioStream - Captura de Áudio

## Objetivo do Projeto

Este projeto tem como objetivo capturar o áudio que está sendo reproduzido no sistema operacional Windows e reproduzi-lo em um servidor que pode ser acessado por outros dispositivos.

## Funcionalidade Atual

No momento, o projeto apenas:
- **Captura o áudio do sistema** usando `WasapiLoopbackCapture` da biblioteca NAudio
- **Salva o áudio capturado** em um arquivo WAV na área de trabalho

A captura é feita via loopback, ou seja, captura o áudio que está sendo reproduzido no computador (não o microfone).

## Tecnologias Utilizadas

- **.NET 8.0**: Framework principal
- **NAudio 2.2.1**: Biblioteca para captura de áudio no Windows

## Como Executar

### Pré-requisitos

- .NET 8.0 SDK instalado
- Windows (necessário para WASAPI)

### Execução

```bash
cd AudioServer
dotnet run
```

Ao executar, o projeto:
1. Inicia a captura de áudio do sistema
2. Grava 10 segundos de áudio em `gravado.wav` na área de trabalho
3. Encerra a aplicação

## Notas Técnicas

- O projeto utiliza o formato de áudio nativo do dispositivo para evitar distorções
- A captura é feita via loopback, capturando o que está sendo reproduzido, não o microfone

