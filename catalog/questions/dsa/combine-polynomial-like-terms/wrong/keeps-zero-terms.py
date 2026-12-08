def combine_like_terms(coefficients: list[int], degrees: list[int]) -> list[list[int]]:
    # Wrong on purpose: a degree whose total cancels to zero is still listed.
    totals = {}
    for coefficient, degree in zip(coefficients, degrees):
        totals[degree] = totals.get(degree, 0) + coefficient
    return [[totals[degree], degree] for degree in sorted(totals, reverse=True)]
