def longest_palindrome_subseq(s: str) -> int:
    # Wrong on purpose: on a mismatch only the left end moves, so a letter that could pair later is lost.
    left, right = 0, len(s) - 1
    total = 0
    while left < right:
        if s[left] == s[right]:
            total += 2
            left += 1
            right -= 1
        else:
            left += 1
    if left == right:
        total += 1
    return total
