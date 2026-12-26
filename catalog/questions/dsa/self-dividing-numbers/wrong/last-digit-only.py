def self_dividing_numbers(left: int, right: int) -> list[int]:
    # Wrong on purpose: only the units digit is tested.
    result = []
    for n in range(left, right + 1):
        d = n % 10
        r = n % d if d != 0 else None
        if r == 0:
            result.append(n)
    return result
