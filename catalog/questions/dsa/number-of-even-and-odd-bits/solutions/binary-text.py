def even_odd_bit(n):
    digits = format(n, "b")
    even = 0
    odd = 0
    for index in range(len(digits)):
        position = len(digits) - 1 - index
        if digits[index] == "1":
            if position % 2 == 0:
                even += 1
            else:
                odd += 1
    return [even, odd]
