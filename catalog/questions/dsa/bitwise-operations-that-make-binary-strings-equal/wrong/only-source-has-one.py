def make_strings_equal(s: str, target: str) -> bool:
    # Wrong on purpose: looks only at s, so a target with no 1 is accepted whenever s has a 1.
    return "1" in s or s == target
