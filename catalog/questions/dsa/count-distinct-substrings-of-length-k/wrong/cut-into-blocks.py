def count_distinct_substrings(password: str, k: int) -> int:
    # Wrong on purpose: jumps k letters at a time, so it misses every overlapping piece.
    seen = set()
    for i in range(0, len(password) - k + 1, k):
        seen.add(password[i:i + k])
    return len(seen)
