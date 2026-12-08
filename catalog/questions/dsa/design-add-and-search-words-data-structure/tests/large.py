"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, lo, hi, letters):
    return "".join(letters[rng.int(0, len(letters) - 1)] for _ in range(rng.int(lo, hi)))


def _query(rng, word):
    chars = list(word)
    for i in rng.sample(list(range(len(chars))), rng.int(0, min(2, len(chars)))):
        chars[i] = "."
    return "".join(chars)


def _session(rng, adds, searches, lo, hi, letters):
    ops = ["add"] * adds + ["search"] * searches
    rng.shuffle(ops)
    stored = []
    calls, inputs = ["WordDictionary"], [[]]
    for op in ops:
        if op == "add":
            word = _word(rng, lo, hi, letters)
            stored.append(word)
            calls.append("add_word")
            inputs.append([word])
        else:
            if stored and rng.int(0, 1) == 1:
                query = _query(rng, stored[rng.int(0, len(stored) - 1)])
            else:
                query = _query(rng, _word(rng, lo, hi, letters))
            calls.append("search")
            inputs.append([query])
    return {"calls": calls, "inputs": inputs}


def random_session(rng):
    return _session(rng, 5000, 5000, 1, 25, ALPHABET)


def shared_prefix(rng):
    # Every stored word is 25 letters and starts with 24 a's, so a search that scans the list
    # compares about 25 letters with each word. Each query ends in c, so nothing matches.
    ops = ["add"] * 5000 + ["search"] * 5000
    rng.shuffle(ops)
    calls, inputs = ["WordDictionary"], [[]]
    for op in ops:
        if op == "add":
            calls.append("add_word")
            inputs.append(["a" * 24 + ("a" if rng.int(0, 1) == 0 else "b")])
        else:
            chars = list("a" * 24) + ["c"]
            for i in rng.sample(list(range(24)), rng.int(0, 2)):
                chars[i] = "."
            calls.append("search")
            inputs.append(["".join(chars)])
    return {"calls": calls, "inputs": inputs}
