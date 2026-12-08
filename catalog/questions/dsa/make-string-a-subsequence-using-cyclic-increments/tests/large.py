"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_yes(rng):
    # str2 is picked out of str1 position by position, and some picked letters are bumped.
    str1 = [chr(97 + rng.int(0, 25)) for _ in range(N)]
    str2 = []
    for c in str1:
        if rng.int(0, 1) == 0:
            if rng.int(0, 1) == 0:
                str2.append(c)
            else:
                str2.append("a" if c == "z" else chr(ord(c) + 1))
    if not str2:
        str2.append(str1[0])
    return {"str1": "".join(str1), "str2": "".join(str2)}


def random_no(rng):
    str1 = [chr(97 + rng.int(0, 25)) for _ in range(N)]
    str2 = [chr(97 + rng.int(0, 25)) for _ in range(N)]
    return {"str1": "".join(str1), "str2": "".join(str2)}


def all_z(rng):
    return {"str1": "z" * N, "str2": "a" * N}
