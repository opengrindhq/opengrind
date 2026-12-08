def swap_two_numbers(x: int, y: int) -> list[int]:
    x ^= y
    y ^= x
    x ^= y
    return [x, y]
