def make_strings_equal(s: str, target: str) -> bool:
    # Wrong on purpose: only checks that both strings contain a 1, so equal strings with no 1 are refused.
    return "1" in s and "1" in target
