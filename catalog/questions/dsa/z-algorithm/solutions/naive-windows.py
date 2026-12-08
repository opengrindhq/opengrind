def count_occurrences(text: str, pattern: str) -> int:
    n, m = len(text), len(pattern)
    count = 0
    for start in range(n - m + 1):
        k = 0
        while k < m and text[start + k] == pattern[k]:
            k += 1
        if k == m:
            count += 1
    return count
