def count_equal_freq_substrings(s: str) -> int:
    seen = set()
    n = len(s)
    for start in range(n):
        counts = [0] * 10
        for end in range(start, n):
            digit = int(s[end])
            counts[digit] += 1
            present = [c for c in counts if c > 0]  # digits not in the substring don't matter
            balanced = all(c == present[0] for c in present)
            if balanced:
                substring = s[start:end + 1]
                seen.add(substring)
    return len(seen)
