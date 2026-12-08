def is_palindrome_in_base(x, base):
    digits = []
    while x:
        digits.append(x % base)
        x //= base
    return digits == digits[::-1]


def is_palindrome_in_base_10(x):
    s = str(x)
    return s == s[::-1]


def k_mirror(k, n):
    # Test every positive integer in turn, in both bases.
    total = 0
    found = 0
    x = 1
    while found < n:
        if is_palindrome_in_base_10(x) and is_palindrome_in_base(x, k):
            total += x
            found += 1
        x += 1
    return total
