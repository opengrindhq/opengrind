def min_palindrome_gap(x: int) -> int:
    limit = 1 << x.bit_length()  # the first number with one more bit than x
    for total in range(x + 1, limit):
        y = total - x
        forwards = bin(total)[2:]
        backwards = forwards[::-1]
        if forwards == backwards:
            return y
    return -1
