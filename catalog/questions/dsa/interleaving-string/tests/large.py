"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LEN = 100


def _letters(rng, n, alphabet):
    return "".join(chr(97 + rng.int(0, alphabet - 1)) for _ in range(n))


def interleave_random(rng):
    # Build s3 by taking letters from s1 and s2 in a random order: the answer is yes.
    s1 = _letters(rng, LEN, 3)
    s2 = _letters(rng, LEN, 3)
    slots = [1] * LEN + [2] * LEN
    rng.shuffle(slots)
    i = j = 0
    out = []
    for slot in slots:
        if slot == 1:
            out.append(s1[i])
            i += 1
        else:
            out.append(s2[j])
            j += 1
    return {"s1": s1, "s2": s2, "s3": "".join(out)}


def mutate_random(rng):
    # The same kind of weave, with one letter of s3 changed: often a no.
    args = interleave_random(rng)
    s3 = args["s3"]
    k = rng.int(0, len(s3) - 1)
    new = "a" if s3[k] != "a" else "b"
    args["s3"] = s3[:k] + new + s3[k + 1:]
    return args


def a_heavy_no(rng):
    # Every letter is an a, except one b at the end that neither string has.
    return {"s1": "a" * LEN, "s2": "a" * LEN, "s3": "a" * (2 * LEN - 1) + "b"}
