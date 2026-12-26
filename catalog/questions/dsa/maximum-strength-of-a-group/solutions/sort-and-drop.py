def max_strength(nums: list[int]) -> int:
    positives = [x for x in nums if x > 0]
    negatives = sorted(x for x in nums if x < 0)  # largest size first
    if len(negatives) % 2 == 1:
        # Leave out the smallest size: the product loses the least.
        negatives.pop()
    chosen = positives + negatives
    if not chosen:
        # Nothing is kept: a zero beats a lone negative. With no zero, the list is that one score.
        return 0 if 0 in nums else max(nums)
    product = 1
    for x in chosen:
        product *= x
    return product
