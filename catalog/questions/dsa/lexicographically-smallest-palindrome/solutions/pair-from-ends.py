def make_smallest_palindrome(s: str) -> str:
    chars = list(s)
    i, j = 0, len(chars) - 1
    while i < j:
        left, right = chars[i], chars[j]
        smaller = min(left, right)
        chars[i] = chars[j] = smaller
        i += 1
        j -= 1
    return "".join(chars)
