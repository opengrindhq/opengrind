def sort_transformed_array(nums: list[int], a: int, b: int, c: int) -> list[int]:
    # Wrong on purpose: always fills from the back with the larger end, as if a were never negative.
    def f(x: int) -> int:
        return a * x * x + b * x + c

    n = len(nums)
    out = [0] * n
    left, right = 0, n - 1
    for pos in range(n - 1, -1, -1):
        left_value = f(nums[left])
        right_value = f(nums[right])
        if left_value >= right_value:
            out[pos] = left_value
            left += 1
        else:
            out[pos] = right_value
            right -= 1
    return out
