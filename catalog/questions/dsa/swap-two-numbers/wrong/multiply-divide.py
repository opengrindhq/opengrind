def swap_two_numbers(x: int, y: int) -> list[int]:
    x = x * y
    y = x // y
    x = x // y
    return [x, y]
