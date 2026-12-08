def count_palindromes_from(s: str, start: int, min_len: int) -> int:
    # Wrong on purpose: the minimum length is never checked.
    n = len(s)
    l = start - 1
    count = 0
    for right in range(l, n):
        a, b = l, right
        while a < b and s[a] == s[b]:
            a += 1
            b -= 1
        if a >= b:
            count += 1
    return count
