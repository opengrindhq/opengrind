# Wrong on purpose: stops scanning at N = 100,000 (the input size limit), so a large x runs out of N first.
def first_terms(x: int) -> list[int]:
    result = []
    n = 0
    while len(result) < x and n < 100000:
        value = 3 * n + 2
        if value % 4 != 0:
            result.append(value)
        n += 1
    return result
