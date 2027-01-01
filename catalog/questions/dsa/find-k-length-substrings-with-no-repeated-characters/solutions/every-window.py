def count_distinct_k_substrings(s: str, k: int) -> int:
    total = 0
    for start in range(len(s) - k + 1):
        window = s[start:start + k]
        letters = set(window)
        if len(letters) == k:
            total += 1
    return total
