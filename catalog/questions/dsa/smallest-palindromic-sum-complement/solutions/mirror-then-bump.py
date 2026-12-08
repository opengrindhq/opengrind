def min_palindrome_gap(x: int) -> int:
    bits = bin(x)[2:]
    n = len(bits)
    half = (n + 1) // 2
    drop = n % 2

    def build(top: str) -> int:
        return int(top + top[::-1][drop:], 2)

    top = bits[:half]
    if build(top) > x:
        return build(top) - x
    bumped = int(top, 2) + 1
    if bumped >= 1 << half:
        return -1
    return build(format(bumped, 'b')) - x
