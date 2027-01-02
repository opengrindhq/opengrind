def min_additions(s: str) -> int:
    # Wrong on purpose: separate blocks of the same letter are counted as one block.
    return abs(s.count("a") - s.count("b"))
