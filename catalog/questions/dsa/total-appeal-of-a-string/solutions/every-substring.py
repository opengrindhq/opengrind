def appeal_sum(s: str) -> int:
    total = 0
    for start in range(len(s)):
        seen = set()
        for end in range(start, len(s)):
            seen.add(s[end])
            total += len(seen)
    return total
