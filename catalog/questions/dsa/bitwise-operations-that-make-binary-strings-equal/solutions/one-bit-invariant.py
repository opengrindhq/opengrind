def make_strings_equal(s: str, target: str) -> bool:
    # Equal strings need no moves. Otherwise both need a 1, since a move never removes the last one.
    return s == target or ("1" in s and "1" in target)
