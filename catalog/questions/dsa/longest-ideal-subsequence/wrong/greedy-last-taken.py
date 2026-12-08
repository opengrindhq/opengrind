def longest_ideal_string(s: str, k: int) -> int:
    # Wrong on purpose: keep each letter that fits after the last letter kept, and never reconsider.
    last = None
    count = 0
    for ch in s:
        if last is None or abs(ord(ch) - ord(last)) <= k:
            last = ch
            count += 1
    return count
