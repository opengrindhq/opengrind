def sort_transformed_array(nums: list[int], a: int, b: int, c: int) -> list[int]:
    def f(x: int) -> int:
        return a * x * x + b * x + c

    n = len(nums)
    out = [0] * n
    left, right = 0, n - 1
    if a >= 0:
        # The curve rises away from its turn, so the largest unplaced result is at an end. Fill from the back.
        pos = n - 1
        while left <= right:
            if f(nums[left]) >= f(nums[right]):
                out[pos] = f(nums[left])
                left += 1
            else:
                out[pos] = f(nums[right])
                right -= 1
            pos -= 1
    else:
        # The curve falls away from its turn, so the smallest unplaced result is at an end. Fill from the front.
        pos = 0
        while left <= right:
            if f(nums[left]) <= f(nums[right]):
                out[pos] = f(nums[left])
                left += 1
            else:
                out[pos] = f(nums[right])
                right -= 1
            pos += 1
    return out
