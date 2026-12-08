def reverse_digits(x):
    r = 0
    while x:
        r = r * 10 + x % 10
        x //= 10
    return r


def is_palindrome_in_base(x, base):
    digits = []
    while x:
        digits.append(x % base)
        x //= base
    return digits == digits[::-1]


def k_mirror(k, n):
    # Wrong on purpose: the range stops one short, so each length misses its all-nines palindrome (9, 99, 9999, ...).
    total = 0
    found = 0
    length = 1
    while True:
        half_len = (length + 1) // 2
        for half in range(10 ** (half_len - 1), 10 ** half_len - 1):
            if length % 2:
                pal = half * 10 ** (half_len - 1) + reverse_digits(half // 10)
            else:
                pal = half * 10 ** half_len + reverse_digits(half)
            if is_palindrome_in_base(pal, k):
                total += pal
                found += 1
                if found == n:
                    return total
        length += 1
