def make_smallest_palindrome(s: str) -> str:
    chars = list(s)
    i, j = 0, len(chars) - 1
    while i < j:
        smaller = min(chars[i], chars[j])
        chars[i] = chars[j] = smaller
        i += 1
        j -= 1
    return "".join(chars)
