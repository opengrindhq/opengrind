def find_maximum_number(k: int, x: int) -> int:
    total = 0
    num = 0
    while True:
        num += 1
        for position in range(x, num.bit_length() + 1, x):
            total += (num >> (position - 1)) & 1
        if total > k:
            return num - 1
