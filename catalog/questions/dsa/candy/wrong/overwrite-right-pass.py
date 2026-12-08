def candy(ratings: list[int]) -> int:
    # Wrong on purpose: the right to left pass overwrites the counts from the left pass, even when they were higher.
    n = len(ratings)
    c = [1] * n
    for i in range(1, n):
        if ratings[i] > ratings[i - 1]:
            c[i] = c[i - 1] + 1
    for i in range(n - 2, -1, -1):
        if ratings[i] > ratings[i + 1]:
            c[i] = c[i + 1] + 1
    return sum(c)
