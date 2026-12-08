def min_cut(s: str) -> int:
    # Wrong on purpose: always cut off the longest palindrome that starts at the front.
    cuts = -1
    start = 0
    while start < len(s):
        end = len(s)
        while s[start:end] != s[start:end][::-1]:
            end -= 1
        cuts += 1
        start = end
    return cuts
