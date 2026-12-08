def sort_transformed_array(nums: list[int], a: int, b: int, c: int) -> list[int]:
    # Wrong on purpose: always fills from the back with the larger end, as if a were never negative.
    def f(x: int) -> int:
        return a * x * x + b * x + c

    n = len(nums)
    out = [0] * n
    left, right = 0, n - 1
    pos = n - 1
    while left <= right:
        if f(nums[left]) >= f(nums[right]):
            out[pos] = f(nums[left])
            left += 1
        else:
            out[pos] = f(nums[right])
            right -= 1
        pos -= 1
    return out
