def check_palindrome_formation(a: str, b: str) -> bool:
    # Wrong on purpose: walks in from both ends for a and b, and never tries b and a swapped.
    i, j = 0, len(a) - 1
    while i < j and a[i] == b[j]:
        i += 1
        j -= 1
    if i >= j:
        return True
    middle_a = a[i:j + 1]
    middle_b = b[i:j + 1]
    return middle_a == middle_a[::-1] or middle_b == middle_b[::-1]
