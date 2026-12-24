def count_set_bits(n: int) -> int:
    total = 0
    for i in range(1, n + 1):
        ones = bin(i).count('1')
        total += ones
    return total % 1000000007
