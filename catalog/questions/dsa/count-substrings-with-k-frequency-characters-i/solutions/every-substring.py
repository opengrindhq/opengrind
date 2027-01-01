def number_of_substrings(s: str, k: int) -> int:
    n = len(s)
    total = 0
    for start in range(n):
        found = 0
        for end in range(start, n):
            # Count the letters of s[start..end] from scratch.
            counts = [0] * 26
            for i in range(start, end + 1):
                counts[ord(s[i]) - ord("a")] += 1
            if max(counts) >= k:
                found += 1
        total += found
    return total
