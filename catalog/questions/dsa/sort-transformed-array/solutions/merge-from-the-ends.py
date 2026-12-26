def sort_transformed_array(nums: list[int], a: int, b: int, c: int) -> list[int]:
    def f(x: int) -> int:
        return a * x * x + b * x + c

    n = len(nums)
    out = [0] * n
    left, right = 0, n - 1
    if a >= 0:
        # A valley or a slope: nothing between the ends is above both, so place the largest result first, from the back.
        pos, step = n - 1, -1
    else:
        # A hill: nothing between the ends is below both, so place the smallest result first, from the front.
        pos, step = 0, 1
    while left <= right:
        left_value = f(nums[left])
        right_value = f(nums[right])
        if a >= 0:
            take_left = left_value >= right_value
        else:
            take_left = left_value <= right_value
        if take_left:
            value = left_value
            left += 1
        else:
            value = right_value
            right -= 1
        out[pos] = value
        pos += step
    return out
