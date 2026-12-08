def max_strength(nums: list[int]) -> int:
    # Wrong on purpose: an empty group is answered with 0, even when no zero is in the list.
    positives = [x for x in nums if x > 0]
    negatives = sorted(x for x in nums if x < 0)
    if len(negatives) % 2 == 1:
        negatives.pop()
    chosen = positives + negatives
    if not chosen:
        return 0
    product = 1
    for x in chosen:
        product *= x
    return product
