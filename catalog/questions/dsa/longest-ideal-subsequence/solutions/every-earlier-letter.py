def longest_ideal_string(s: str, k: int) -> int:
    # best[i] is the longest ideal string that ends at position i. Alone, a letter is a string of 1.
    best = [1] * len(s)
    for i in range(len(s)):
        for j in range(i):
            if abs(ord(s[i]) - ord(s[j])) <= k:
                best[i] = max(best[i], best[j] + 1)
    return max(best)
