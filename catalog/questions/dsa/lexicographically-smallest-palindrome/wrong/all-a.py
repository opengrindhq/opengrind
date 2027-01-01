def make_smallest_palindrome(s: str) -> str:
    # Wrong on purpose: every pair that differs becomes a pair of a's, whatever it costs.
    chars = list(s)
    i, j = 0, len(chars) - 1
    while i < j:
        if chars[i] != chars[j]:
            chars[i] = chars[j] = "a"
        i += 1
        j -= 1
    return "".join(chars)
