def count_k_distinct(s: str, k: int) -> int:
    total = 0
    for start in range(len(s)):
        seen = set()
        for end in range(start, len(s)):
            seen.add(s[end])
            if len(seen) > k:
                break
            if len(seen) == k:
                total += 1
    return total
