def get_max_len(nums: list[int]) -> int:
    # pos: longest run ending here with a positive product; neg: with a negative product.
    pos, neg, best = 0, 0, 0
    for i, x in enumerate(nums):
        if x == 0:
            pos, neg = 0, 0
        elif x > 0:
            pos, neg = pos + 1, (neg + 1 if neg > 0 else 0)
        else:
            pos, neg = (neg + 1 if neg > 0 else 0), pos + 1
        best = max(best, pos)
    return best
