def digits_two_five(limit: int) -> list[int]:
    result = []
    for n in range(1, limit):
        if set(str(n)) <= {'2', '5'}:  # no digit besides 2 and 5
            result.append(n)
    return result
