def self_dividing_numbers(left: int, right: int) -> list[int]:
    # Wrong on purpose: only the units digit is tested.
    result = []
    for n in range(left, right + 1):
        d = n % 10
        if d != 0 and n % d == 0:
            result.append(n)
    return result
