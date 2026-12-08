def common_digit(a: int, b: int, c: int) -> int:
    shared = set(str(a)) & set(str(b)) & set(str(c))
    if not shared:
        return -1
    return int(shared.pop())
