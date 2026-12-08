def count_distinct_k_substrings(s: str, k: int) -> int:
    total = 0
    for start in range(len(s) - k + 1):
        if len(set(s[start:start + k])) == k:
            total += 1
    return total
