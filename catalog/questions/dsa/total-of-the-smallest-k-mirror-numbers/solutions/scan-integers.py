def reads_same_in_base(x, base):
    digits = []
    while x:
        digits.append(x % base)
        x //= base
    return digits == digits[::-1]


def k_mirror(k, n):
    total = 0
    x = 0
    for found in range(1, n + 1):
        # Test every integer after the last one kept, in both bases.
        x += 1
        while str(x) != str(x)[::-1] or not reads_same_in_base(x, k):
            x += 1
        total += x
    return total
