def check_zero_ones(s: str) -> bool:
    # Wrong on purpose: compares how many 1s and 0s there are, not the longest blocks.
    return s.count("1") > s.count("0")
