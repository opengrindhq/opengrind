"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _word(rng, length):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(length))


def _one_change(rng, word):
    # Replace one letter with a different letter.
    i = rng.int(0, len(word) - 1)
    letter = chr(97 + (ord(word[i]) - 97 + rng.int(1, 25)) % 26)
    return word[:i] + letter + word[i + 1:]


def dictionary_of_random_words(rng):
    # 100 random words of the longest length, then 100 searches: a change of a stored word,
    # a stored word as it is, and a word with two changes.
    words = [_word(rng, 100) for _ in range(100)]
    inputs = [[], [words]]
    for i in range(100):
        base = words[i]
        if i % 3 == 0:
            search = _one_change(rng, base)
        elif i % 3 == 1:
            search = base
        else:
            search = _one_change(rng, _one_change(rng, base))
        inputs.append([search])
    return {"calls": ["MagicDictionary", "build_dict"] + ["search"] * 100, "inputs": inputs}


def one_away_cluster(rng):
    # Every stored word is one change away from the same base word, each change at a different position.
    base = _word(rng, 100)
    words = []
    for k in range(100):
        letter = chr(97 + (ord(base[k]) - 97 + rng.int(1, 25)) % 26)
        words.append(base[:k] + letter + base[k + 1:])
    # Searches: the base word (one change from every stored word), a rotation of one stored word, and that stored word.
    rotated = words[7][1:] + words[7][:1]
    return {"calls": ["MagicDictionary", "build_dict", "search", "search", "search"],
            "inputs": [[], [words], [base], [rotated], [words[7]]]}
