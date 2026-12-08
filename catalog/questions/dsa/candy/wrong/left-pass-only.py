def candy(ratings: list[int]) -> int:
    # Wrong on purpose: only the left neighbor is checked, so a falling run never raises the children on its left.
    c = [1] * len(ratings)
    for i in range(1, len(ratings)):
        if ratings[i] > ratings[i - 1]:
            c[i] = c[i - 1] + 1
    return sum(c)
