def product_except_self(nums: list[int]) -> list[int]:
    # Wrong on purpose: divides the product of everything by each number.
    total = 1
    for value in nums:
        total *= value
    return [total // value for value in nums]
