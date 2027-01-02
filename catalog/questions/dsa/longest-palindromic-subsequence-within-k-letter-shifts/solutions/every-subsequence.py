def longest_palindromic_subsequence(s: str, k: int) -> int:
    n = len(s)
    best = 0
    # Each bit of mask says whether that letter of s is kept. At least one letter always is.
    for mask in range(1, 1 << n):
        picked = [i for i in range(n) if mask >> i & 1]
        kept = "".join(s[i] for i in picked)
        length = len(kept)
        cost = 0
        left, right = 0, length - 1
        # Pair the kept letters from the outside in, and add up what each pair costs to match.
        while left < right:
            gap = abs(ord(kept[left]) - ord(kept[right]))
            cost += min(gap, 26 - gap)
            left += 1
            right -= 1
        if cost <= k and length > best:
            best = length
    return best
