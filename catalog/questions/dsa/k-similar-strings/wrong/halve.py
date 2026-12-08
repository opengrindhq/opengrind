def k_similarity(s1: str, s2: str) -> int:
    # Wrong on purpose: assume every swap fixes two wrong letters, so count the wrong positions and halve.
    return sum(a != b for a, b in zip(s1, s2)) // 2
