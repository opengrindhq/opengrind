def make_smallest_palindrome(s: str) -> str:
    # Wrong on purpose: the right half is always overwritten with the mirror of the left half.
    chars = list(s)
    n = len(chars)
    for i in range(n // 2):
        chars[n - 1 - i] = chars[i]
    return "".join(chars)
