def check_ones_segment(s: str) -> bool:
    # Wrong on purpose: only looks for two zeros in a row.
    return "00" not in s
