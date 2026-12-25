# Wrong on purpose: drops the values whose N leaves remainder 1, instead of the values that are multiples of 4.
def first_terms(x: int) -> list[int]:
    result = []
    n = 0
    while len(result) < x:
        if n % 4 != 1:
            result.append(3 * n + 2)
        n += 1
    return result
