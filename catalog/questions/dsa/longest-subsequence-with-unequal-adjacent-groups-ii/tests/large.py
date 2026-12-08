"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000
LENGTH = 10


def _cube_words(rng):
    # N distinct words of length 10 over the letters a and b: every bit pattern of a 10-bit number.
    picked = rng.sample(range(1 << LENGTH), N)
    return ["".join("ab"[(v >> p) & 1] for p in range(LENGTH)) for v in picked]


def cube_random_groups(rng):
    return {"words": _cube_words(rng), "groups": [rng.int(1, 3) for _ in range(N)]}


def cube_distinct_groups(rng):
    # Every group is different, so only the one-letter rule limits the chain.
    return {"words": _cube_words(rng), "groups": rng.sample(range(1, N + 1), N)}


def mixed_lengths_one_group(rng):
    # Words of mixed lengths over a, b and c, all in one group, so no two picks can be neighbours.
    seen, words = set(), []
    while len(words) < N:
        word = "".join("abc"[rng.int(0, 2)] for _ in range(rng.int(1, LENGTH)))
        if word not in seen:
            seen.add(word)
            words.append(word)
    return {"words": words, "groups": [1] * N}
