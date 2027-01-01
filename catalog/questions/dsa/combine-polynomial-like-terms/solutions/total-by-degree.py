def combine_like_terms(coefficients: list[int], degrees: list[int]) -> list[list[int]]:
    totals = {}
    for coefficient, degree in zip(coefficients, degrees):
        before = totals.get(degree, 0)
        total = before + coefficient
        totals[degree] = total
    order = sorted(totals, reverse=True)
    result = []
    for degree in order:
        kept = totals[degree]
        if kept != 0:
            result.append([kept, degree])
    return result
