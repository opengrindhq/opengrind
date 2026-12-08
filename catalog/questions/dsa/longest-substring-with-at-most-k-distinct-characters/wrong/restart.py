def longest_substring_at_most_k(s: str, k: int) -> int:
    best = 0
    start = 0
    seen = set()
    for i, ch in enumerate(s):
        if ch not in seen and len(seen) == k:
            best = max(best, i - start)
            start = i
            seen = set()
        seen.add(ch)
    return max(best, len(s) - start)
