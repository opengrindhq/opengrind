def count_equal_freq_substrings(s: str) -> int:
    # Wrong on purpose: counts every balanced substring by position and never removes repeats.
    counted = []
    n = len(s)
    for start in range(n):
        counts = [0] * 10
        for end in range(start, n):
            digit = int(s[end])
            counts[digit] += 1
            present = [c for c in counts if c > 0]
            balanced = all(c == present[0] for c in present)
            if balanced:
                substring = s[start:end + 1]
                counted.append(substring)
    return len(counted)
