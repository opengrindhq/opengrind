def even_odd_bit(n):
    even = 0
    odd = 0
    for position, digit in enumerate(bin(n)[2:]):
        if digit == "1":
            if position % 2 == 0:
                even += 1
            else:
                odd += 1
    return [even, odd]
