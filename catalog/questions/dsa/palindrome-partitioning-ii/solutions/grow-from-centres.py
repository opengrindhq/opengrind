def min_cut(s: str) -> int:
    n = len(s)
    # cuts[r] is the fewest cuts that split the first r + 1 letters into palindromes.
    cuts = list(range(n))
    for center in range(n):
        for left, right in ((center, center), (center, center + 1)):
            while left >= 0 and right < n and s[left] == s[right]:
                # s[left..right] is a palindrome, so it can be the last piece.
                cost = 0 if left == 0 else cuts[left - 1] + 1
                cuts[right] = min(cuts[right], cost)
                left -= 1
                right += 1
    return cuts[n - 1]
