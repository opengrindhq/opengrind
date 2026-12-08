def pair_ratings(ratings: list[int]) -> list[list[int]]:
    # Wrong on purpose: pairs the ratings in input order and never sorts them.
    n = len(ratings)
    if n % 2 == 1:
        return [[-1]]
    return [[ratings[i], ratings[i + 1]] for i in range(0, n, 2)]
