def check_ones_segment(s: str) -> bool:
    # Wrong on purpose: counts zeros instead of looking at where they sit.
    return s.count("0") <= 1
