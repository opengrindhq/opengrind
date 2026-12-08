def max_good_number(nums: list[int]) -> int:
    # Wrong on purpose: joins the numbers from largest to smallest and never tries another order.
    joined = "".join(format(x, "b") for x in sorted(nums, reverse=True))
    return int(joined, 2)
