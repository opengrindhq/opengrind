def sort_array_by_parity(nums: list[int]) -> list[int]:
    left, right = 0, len(nums) - 1
    while left < right:
        front, back = nums[left], nums[right]
        if front % 2 == 0:
            left += 1
        elif back % 2 == 1:
            right -= 1
        else:
            # An odd number on the left and an even one on the right: each is on the side the other needs.
            nums[left], nums[right] = back, front
            left += 1
            right -= 1
    return nums
