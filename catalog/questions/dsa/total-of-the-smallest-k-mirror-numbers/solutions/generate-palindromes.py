def reverse_digits(x):
    r = 0
    while x:
        r = r * 10 + x % 10
        x //= 10
    return r


def digits_backwards(x, base):
    # The last digit comes out first.
    digits = []
    while x:
        digits.append(x % base)
        x //= base
    return digits


def k_mirror(k, n):
    total = 0
    found = 0
    length = 1
    while True:
        # A base 10 palindrome is set by its first half; an odd length uses the middle digit once.
        half_len = (length + 1) // 2
        for half in range(10 ** (half_len - 1), 10 ** half_len):
            if length % 2:
                pal = half * 10 ** (half_len - 1) + reverse_digits(half // 10)
            else:
                pal = half * 10 ** half_len + reverse_digits(half)
            backwards = digits_backwards(pal, k)
            forwards = backwards[::-1]
            if forwards == backwards:
                total += pal
                found += 1
                if found == n:
                    return total
        length += 1
