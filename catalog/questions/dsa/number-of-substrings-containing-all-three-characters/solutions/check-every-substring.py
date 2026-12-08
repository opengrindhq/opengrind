def number_of_substrings(s: str) -> int:
    total = 0
    n = len(s)
    for start in range(n):
        seen = set()
        for end in range(start, n):
            seen.add(s[end])
            if len(seen) == 3:
                total += 1
    return total
