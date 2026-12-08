def three_equal_parts(arr: list[int]) -> list[int]:
    # Wrong on purpose: equal counts of ones are taken to mean equal values, so the bits are never compared.
    ones = [i for i, bit in enumerate(arr) if bit == 1]
    if not ones:
        return [0, 2]
    if len(ones) % 3 != 0:
        return [-1, -1]
    t = len(ones) // 3
    return [ones[t - 1], ones[2 * t]]
