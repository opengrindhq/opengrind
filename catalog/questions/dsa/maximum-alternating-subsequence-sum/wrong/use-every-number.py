def max_alternating_sum(nums: list[int]) -> int:
    # Wrong on purpose: every number is kept, so a small first number makes a large second one count against the score.
    return sum(x if i % 2 == 0 else -x for i, x in enumerate(nums))
