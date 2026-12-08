#!/usr/bin/env python3
"""Converts Smart Turn v3.2 (fp32 ONNX) into the compiled Core ML model the app ships.

    uv venv -p 3.12 /tmp/st && VIRTUAL_ENV=/tmp/st uv pip install \
        coremltools==9.0 torch==2.7.0 torchvision==0.22.0 onnx2torch==1.5.15 onnx==1.23.2 onnxruntime==1.32.0 numpy==2.5.5
    /tmp/st/bin/python -I tools/smart-turn-coreml/convert.py            # from mac/

It downloads the published file (checked against its SHA-256), fixes the batch to 1, folds the shape
arithmetic with ONNX Runtime's basic optimiser, turns the graph into PyTorch, traces it, and converts that
to an fp32 ML program. It then checks the result against ONNX Runtime on the CPU (the reference the app
used before) on 64 inputs and refuses to write it if any score moves by more than 1e-4. fp16 and int8
versions exist but change decisions; see the decision. The output replaces
Sources/OpenGrindAudio/Resources/SmartTurn/smart-turn-v3.2.mlmodelc.
"""

import hashlib
import os
import shutil
import subprocess
import sys
import tempfile
import urllib.request

import numpy as np

URL = "https://huggingface.co/pipecat-ai/smart-turn-v3/resolve/main/smart-turn-v3.2-gpu.onnx"
SHA256 = "ab8dc64b88713f90b571c15b714bd1330e6c883cad8763dacf65c9376dc539be"
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "..", "..", "Sources", "OpenGrindAudio", "Resources", "SmartTurn")
NAME = "smart-turn-v3.2"


def fetch(work):
    path = os.path.join(work, "model.onnx")
    urllib.request.urlretrieve(URL, path)
    digest = hashlib.sha256(open(path, "rb").read()).hexdigest()
    if digest != SHA256:
        sys.exit(f"downloaded file has SHA-256 {digest}, expected {SHA256}")
    return path


def inputs(count):
    """Feature-shaped inputs: log-mel-like values (the model's input range is about -1.5 to 2)."""
    rng = np.random.default_rng(0)
    base = rng.normal(-0.2, 0.6, size=(count, 80, 800)).astype(np.float32)
    # Half are padded at the front, as a short turn is.
    for i in range(0, count, 2):
        base[i, :, : rng.integers(100, 700)] = -0.2451516
    return base


def main():
    import coremltools as ct
    import onnx
    import onnxruntime as ort
    import torch
    from onnx2torch import convert

    work = tempfile.mkdtemp()
    source = fetch(work)

    model = onnx.load(source)
    for value in model.graph.input:
        value.type.tensor_type.shape.dim[0].dim_value = 1
    batch1 = os.path.join(work, "batch1.onnx")
    onnx.save(model, batch1)
    options = ort.SessionOptions()
    options.graph_optimization_level = ort.GraphOptimizationLevel.ORT_ENABLE_BASIC
    options.optimized_model_filepath = os.path.join(work, "folded.onnx")
    ort.InferenceSession(batch1, options, providers=["CPUExecutionProvider"])
    folded = onnx.load(options.optimized_model_filepath)
    # onnx2torch refuses Reshape's allowzero=1; with every shape now constant and none holding a 0 it is moot.
    for node in folded.graph.node:
        for attribute in node.attribute:
            if attribute.name == "allowzero":
                attribute.i = 0

    torch_model = convert(folded).eval()
    sample = torch.from_numpy(inputs(1))
    traced = torch.jit.trace(torch_model, sample)
    ml = ct.convert(
        traced,
        inputs=[ct.TensorType(name="input_features", shape=(1, 80, 800), dtype=np.float32)],
        outputs=[ct.TensorType(name="logits")],
        convert_to="mlprogram",
        compute_precision=ct.precision.FLOAT32,
        minimum_deployment_target=ct.target.macOS15,
    )
    ml.short_description = "Smart Turn v3.2 (fp32): probability that the speaker has finished their turn."
    ml.license = "BSD-2-Clause (Smart Turn, Daily); MIT (Whisper encoder weights, OpenAI). See LICENSE beside this model."
    ml.version = "3.2"

    # The check: Core ML (CPU and GPU) against ONNX Runtime on the CPU, on the published file itself.
    reference = ort.InferenceSession(source, providers=["CPUExecutionProvider"])
    worst = 0.0
    for units in (ct.ComputeUnit.CPU_ONLY, ct.ComputeUnit.ALL):
        package = os.path.join(work, f"{NAME}.mlpackage")
        ml.save(package)
        loaded = ct.models.MLModel(package, compute_units=units)
        for x in inputs(64):
            expected = reference.run(["logits"], {"input_features": x[None]})[0].item()
            got = float(loaded.predict({"input_features": x[None]})["logits"].item())
            worst = max(worst, abs(expected - got))
    print(f"largest difference from ONNX Runtime over 128 runs: {worst:.2e}")
    if worst > 1e-4:
        sys.exit("the converted model disagrees with the original; nothing written")

    compiled = os.path.join(work, "compiled")
    os.makedirs(compiled)
    subprocess.run(["xcrun", "coremlcompiler", "compile", package, compiled], check=True, stdout=subprocess.DEVNULL)
    target = os.path.join(OUT, f"{NAME}.mlmodelc")
    shutil.rmtree(target, ignore_errors=True)
    shutil.copytree(os.path.join(compiled, f"{NAME}.mlmodelc"), target)
    # Build tools' analytics aren't part of the model.
    shutil.rmtree(os.path.join(target, "analytics"), ignore_errors=True)
    print(f"wrote {os.path.relpath(target)}")


if __name__ == "__main__":
    main()
