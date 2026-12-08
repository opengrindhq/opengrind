def large_equal(rng):
    chars = [chr(rng.int(97, 122)) for _ in range(100)]
    s = "".join(chars)
    return {"a": s, "b": s}


def large_distinct(rng):
    s1 = "".join(chr(rng.int(97, 122)) for _ in range(100))
    s2 = "".join(chr(rng.int(97, 122)) for _ in range(95))
    return {"a": s1, "b": s2}


def large_subsequence(rng):
    pattern = [chr(rng.int(97, 122)) for _ in range(50)]
    s1 = "".join(pattern)
    s2_chars = []
    for c in pattern:
        s2_chars.append(c)
        s2_chars.append(chr(rng.int(97, 122)))
    s2 = "".join(s2_chars)
    return {"a": s1, "b": s2}
