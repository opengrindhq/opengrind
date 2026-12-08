def max_product(s: str) -> int:
    n = len(s)
    full = (1 << n) - 1
    # best[mask]: the longest palindrome made only from the positions in mask.
    best = [0] * (1 << n)
    for mask in range(1 << n):
        chars = [s[i] for i in range(n) if mask >> i & 1]
        if chars == chars[::-1]:
            best[mask] = len(chars)
    # Pass each value on to every larger set that contains it.
    for i in range(n):
        bit = 1 << i
        for mask in range(1 << n):
            if mask & bit:
                best[mask] = max(best[mask], best[mask ^ bit])
    # The second palindrome must avoid the first one's positions, so pair each set with what is left.
    return max(best[mask] * best[full ^ mask] for mask in range(1 << n))
