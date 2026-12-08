def make_integer_beautiful(n: int, target: int) -> int:
    x = 0
    while sum(map(int, str(n + x))) > target:
        x += 1
    return x
