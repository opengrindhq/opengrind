def count_equal_freq_substrings(s: str) -> int:
    seen = set()
    n = len(s)
    for i in range(n):
        counts = [0] * 10
        for j in range(i, n):
            counts[ord(s[j]) - 48] += 1
            present = [c for c in counts if c > 0]
            if all(c == present[0] for c in present):
                seen.add(s[i:j + 1])
    return len(seen)
