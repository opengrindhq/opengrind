"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

ALPHABET = "abc "


def _sentences(rng, prefix_max):
    # 100 distinct sentences: a random prefix, then two letters that encode the index, so none repeat.
    out = []
    for i in range(100):
        size = rng.int(1, prefix_max)
        head = "".join(ALPHABET[rng.int(0, 3)] for _ in range(size))
        out.append(head.replace(" ", "a") + chr(97 + i // 26) + chr(97 + i % 26))
    return out


def random_session(rng):
    sentences = _sentences(rng, 90)
    times = [rng.int(1, 50000) for _ in range(100)]
    calls = ["AutocompleteSystem"]
    inputs = [[sentences, times]]
    typed = 0
    for _ in range(5000):
        if typed > 0 and (typed >= 100 or rng.int(0, 4) == 0):
            c = "#"
            typed = 0
        else:
            c = ALPHABET[rng.int(0, 3)]
            typed += 1
        calls.append("input")
        inputs.append([c])
    return {"calls": calls, "inputs": inputs}


def tied_session(rng):
    # Every sentence starts with fifty a's and all counts sit at the limit, so ties decide almost every answer.
    sentences = ["a" * 50 + chr(97 + i // 26) + chr(97 + i % 26) for i in range(100)]
    times = [50000] * 100
    calls = ["AutocompleteSystem"]
    inputs = [[sentences, times]]
    typed = 0
    for _ in range(5000):
        if typed >= 50:
            c = "#"
            typed = 0
        else:
            c = "a"
            typed += 1
        calls.append("input")
        inputs.append([c])
    return {"calls": calls, "inputs": inputs}


def frequent_hash(rng):
    # Short texts finished often, so the stored sentences grow and their counts keep moving.
    sentences = ["b" + chr(97 + i // 26) + chr(97 + i % 26) for i in range(100)]
    times = [rng.int(1, 10) for _ in range(100)]
    calls = ["AutocompleteSystem"]
    inputs = [[sentences, times]]
    for _ in range(2500):
        word = "b" + ALPHABET[rng.int(0, 2)]
        for c in word:
            calls.append("input")
            inputs.append([c])
        calls.append("input")
        inputs.append(["#"])
    return {"calls": calls[:5000], "inputs": inputs[:5000]}
