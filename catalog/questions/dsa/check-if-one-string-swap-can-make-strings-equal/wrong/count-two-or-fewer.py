def are_almost_equal(s1: str, s2: str) -> bool:
    # Wrong on purpose: any two differing positions are treated as fixable.
    differences = sum(1 for a, b in zip(s1, s2) if a != b)
    return differences <= 2
