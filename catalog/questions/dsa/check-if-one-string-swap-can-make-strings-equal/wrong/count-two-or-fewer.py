def are_almost_equal(s1: str, s2: str) -> bool:
    # Wrong on purpose: two differences are taken as enough, whatever the letters.
    differences = sum(1 for a, b in zip(s1, s2) if a != b)
    return differences <= 2
