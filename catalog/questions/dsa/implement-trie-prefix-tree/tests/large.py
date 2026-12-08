"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcd"


def _word(rng, length):
    return "".join(ALPHABET[rng.int(0, 3)] for _ in range(length))


def random_ops(rng):
    calls, inputs = ["Trie"], [[]]
    for _ in range(30000):
        calls.append(["insert", "search", "starts_with"][rng.int(0, 2)])
        inputs.append([_word(rng, rng.int(1, 8))])
    return {"calls": calls, "inputs": inputs}


def short_ops(rng):
    calls, inputs = ["Trie"], [[]]
    for _ in range(300):
        calls.append(["insert", "search", "starts_with"][rng.int(0, 2)])
        inputs.append([_word(rng, rng.int(1, 5))])
    return {"calls": calls, "inputs": inputs}


def long_words(rng):
    lengths = [2000] + [rng.int(1500, 2000) for _ in range(59)]
    words = ["".join("ab"[rng.int(0, 1)] for _ in range(n)) for n in lengths]
    calls = ["Trie"] + ["insert"] * 60 + ["search"] * 30 + ["starts_with"] * 30
    inputs = [[]] + [[w] for w in words] + [[w] for w in words[:30]] + [[w[:rng.int(1, len(w))]] for w in words[30:]]
    return {"calls": calls, "inputs": inputs}
