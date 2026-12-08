def length_after_transformations(s: str, t: int) -> int:
    # Wrong on purpose: only the z letters of the original string are counted as growing.
    return (len(s) + s.count("z") * t) % (10**9 + 7)
