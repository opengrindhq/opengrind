def min_cut(s: str) -> int:
    n = len(s)
    # cuts[r] is the fewest cuts that split the first r + 1 letters into palindromes.
    cuts = list(range(n))
    for center in range(n):
        for side in (0, 1):  # the letter itself, then the gap after it
            left, right = center, center + side
            while left >= 0 and right < n and s[left] == s[right]:
                # s[left..right] is a palindrome, so it can be the last piece.
                cost = 0
                if left > 0:
                    before = cuts[left - 1]  # already final
                    cost = before + 1
                cuts[right] = min(cuts[right], cost)
                left -= 1
                right += 1
    return cuts[n - 1]
