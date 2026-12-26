def max_strength(nums: list[int]) -> int:
    # Wrong on purpose: when the count of negatives is odd, the largest size is left out.
    positives = [x for x in nums if x > 0]
    negatives = sorted(x for x in nums if x < 0)
    if len(negatives) % 2 == 1:
        negatives.pop(0)
    chosen = positives + negatives
    if not chosen:
        return 0 if 0 in nums else max(nums)
    product = 1
    for x in chosen:
        product *= x
    return product
