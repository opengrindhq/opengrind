def sort_transformed_array(nums: list[int], a: int, b: int, c: int) -> list[int]:
    # Not the optimal answer: the results are sorted from scratch, though the input is already in order.
    results = []
    for x in nums:
        value = a * x * x + b * x + c
        results.append(value)
    out = sorted(results)
    return out
