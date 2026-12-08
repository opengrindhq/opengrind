def max_strength(nums: list[int]) -> int:
    positives = [x for x in nums if x > 0]
    negatives = sorted(x for x in nums if x < 0)  # most negative first
    if len(negatives) % 2 == 1:
        # Leave out the negative closest to zero: it costs the least size.
        negatives.pop()
    chosen = positives + negatives
    if not chosen:
        # Nothing positive and no pair of negatives: a zero beats any negative value.
        return 0 if 0 in nums else max(nums)
    product = 1
    for x in chosen:
        product *= x
    return product
