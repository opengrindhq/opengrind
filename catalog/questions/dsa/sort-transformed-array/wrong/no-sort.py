def sort_transformed_array(nums: list[int], a: int, b: int, c: int) -> list[int]:
    # Wrong on purpose: returns the transformed values in input order, without sorting them.
    return [a * x * x + b * x + c for x in nums]
