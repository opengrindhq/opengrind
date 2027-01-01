def even_odd_bit(n):
    even = 0
    odd = 0
    position = 0
    while n > 0:
        bit = n & 1
        if bit == 1:
            if position % 2 == 0:
                even += 1
            else:
                odd += 1
        n >>= 1
        position += 1
    return [even, odd]
