def check_ones_segment(s: str) -> bool:
    # Wrong on purpose: only looks for two zeros next to each other.
    for i in range(1, len(s)):
        pair = s[i - 1:i + 1]
        if pair == "00":
            return False
    return True
