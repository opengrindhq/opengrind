"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LOWER = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, alphabet, lo, hi):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(rng.int(lo, hi)))


def _mixed(rng, ops, alphabet, lo, hi):
    calls, inputs, stored = ["Trie"], [[]], []
    for _ in range(ops):
        roll = rng.int(0, 9)
        if roll < 3 or not stored:
            word = _word(rng, alphabet, lo, hi)
            stored.append(word)
            calls.append("insert")
            inputs.append([word])
        elif roll == 3:
            index = rng.int(0, len(stored) - 1)
            word = stored[index]
            stored[index] = stored[-1]
            stored.pop()
            calls.append("erase")
            inputs.append([word])
        elif roll < 6:
            calls.append("count_words_equal_to")
            inputs.append([stored[rng.int(0, len(stored) - 1)]])
        else:
            word = stored[rng.int(0, len(stored) - 1)]
            calls.append("count_words_starting_with")
            inputs.append([word[: rng.int(1, len(word))]])
    return {"calls": calls, "inputs": inputs}


def mixed_at_max_calls(rng):
    return _mixed(rng, 30000, "abc", 1, 6)


def long_words_mixed(rng):
    return _mixed(rng, 1200, "ab", 1500, 2000)


def heavy_repeats(rng):
    return _mixed(rng, 30000, "ab", 1, 3)


def small_mixed(rng):
    return _mixed(rng, 40, "abc", 1, 3)


def one_max_word(rng):
    word = _word(rng, LOWER, 2000, 2000)
    return {
        "calls": ["Trie", "insert", "count_words_equal_to", "count_words_starting_with", "erase", "count_words_equal_to"],
        "inputs": [[], [word], [word], [word[:1999]], [word], [word]],
    }
