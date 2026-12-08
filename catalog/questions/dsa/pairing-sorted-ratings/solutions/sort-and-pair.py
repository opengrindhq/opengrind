def pair_ratings(ratings: list[int]) -> list[list[int]]:
    n = len(ratings)
    if n % 2 == 1:
        return [[-1]]
    s = sorted(ratings)
    return [[s[i], s[i + 1]] for i in range(0, n, 2)]
