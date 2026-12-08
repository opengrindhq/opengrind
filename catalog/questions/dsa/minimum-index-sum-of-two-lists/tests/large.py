"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _words(rng, count):
    # Distinct random strings of letters and inner spaces, 1 to 30 characters long.
    alphabet = "abcdefghijklmnopqrstuvwxyz "
    seen = set()
    words = []
    while len(words) < count:
        length = rng.int(1, 30)
        word = "".join(alphabet[rng.int(0, 26)] for _ in range(length))
        if word != word.strip() or word in seen:
            continue
        seen.add(word)
        words.append(word)
    return words


def random_lists(rng):
    # 1,000 strings each; the middle 500 are shared, and the second list is shuffled.
    pool = _words(rng, 1500)
    list2 = pool[500:1500]
    rng.shuffle(list2)
    return {"list1": pool[:1000], "list2": list2}


def mirrored_lists(rng):
    # The second list is the first reversed, so every common string has the same index sum.
    pool = _words(rng, 1000)
    return {"list1": pool, "list2": pool[::-1]}
