def digits_two_five(limit: int) -> list[int]:
    return [n for n in range(1, limit) if set(str(n)) <= {'2', '5'}]
