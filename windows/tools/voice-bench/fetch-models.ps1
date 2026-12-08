# Downloads the ONNX models the bench measures, each at a pinned revision, into a folder outside the repo.
# Run it on Windows: powershell -File fetch-models.ps1 [-Dir C:\vbmodels] [-Skip fp32]
param([string]$Dir = 'C:\vbmodels', [string]$Skip = '')
$ErrorActionPreference = 'Stop'
$hf = 'https://huggingface.co'
$sets = [ordered]@{
  'silero' = @{ base = 'https://raw.githubusercontent.com/snakers4/silero-vad/v6.2.1/src/silero_vad/data'; files = @('silero_vad.onnx') }
  'smartturn' = @{ base = "$hf/pipecat-ai/smart-turn-v3/resolve/f766f81d3cfdf7737ac64aad813d91bbfd56bf93"
    files = @('smart-turn-v3.2-gpu.onnx'); sha256 = @{ 'smart-turn-v3.2-gpu.onnx' = 'ab8dc64b88713f90b571c15b714bd1330e6c883cad8763dacf65c9376dc539be' } }
  'eou' = @{ base = "$hf/soniqo/Parakeet-EOU-120M-ONNX-INT8-160ms/resolve/15d83a75bc4e6ac8c4b571acc660a2c43549c886"
    files = @('parakeet-eou-encoder.onnx','parakeet-eou-decoder.onnx','parakeet-eou-joint.onnx','config.json','vocab.json') }
  'tdt' = @{ base = "$hf/istupakov/parakeet-tdt-0.6b-v2-onnx/resolve/0bbb45a3365852604aef28b538a8f066f4ccaa85"
    files = @('nemo128.onnx','vocab.txt','config.json','decoder_joint-model.onnx','decoder_joint-model.int8.onnx','encoder-model.int8.onnx','encoder-model.onnx','encoder-model.onnx.data') }
  'pocket' = @{ base = "$hf/KevinAHM/pocket-tts-onnx/resolve/58a6d00cf13d239b6748cb0769f35c580a8f606c/onnx/english_2026-04"
    files = @('bundle.json','bos_before_voice.npy','tokenizer.model','text_conditioner.onnx','mimi_encoder.onnx','mimi_decoder.onnx','mimi_decoder_int8.onnx',
              'flow_lm_main.onnx','flow_lm_main_int8.onnx','flow_lm_flow.onnx','flow_lm_flow_int8.onnx') }
}
foreach ($name in $sets.Keys) {
  $set = $sets[$name]
  $out = Join-Path $Dir $name
  New-Item -ItemType Directory -Force $out | Out-Null
  foreach ($f in $set.files) {
    if ($Skip -eq 'fp32' -and $f -in @('encoder-model.onnx','encoder-model.onnx.data')) { continue }
    $dest = Join-Path $out $f
    if (Test-Path $dest) { continue }
    Write-Host "fetch $name/$f"
    & curl.exe -sSL --fail --retry 3 -o "$dest.part" "$($set.base)/$f"
    if ($LASTEXITCODE -ne 0) { throw "download failed: $name/$f" }
    if ($set.sha256 -and $set.sha256[$f]) {
      $got = (Get-FileHash "$dest.part" -Algorithm SHA256).Hash.ToLower()
      if ($got -ne $set.sha256[$f]) { throw "$f has SHA-256 $got, expected $($set.sha256[$f])" }
    }
    Move-Item "$dest.part" $dest
  }
}
Write-Host "models ready in $Dir"
