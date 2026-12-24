def sorted_squares(nums):
    # Wrong on purpose: the smaller end square is appended first, so the front of the answer is filled with the wrong values.
    result = []
    left, right = 0, len(nums) - 1
    while left <= right:
        pos = len(result)
        left_square = nums[left] * nums[left]
        right_square = nums[right] * nums[right]
        if left_square <= right_square:
            result.append(left_square)
            left += 1
        else:
            result.append(right_square)
            right -= 1
    return result
