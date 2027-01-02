def find_the_array_conc_val(nums: list[int]) -> int:
    left, right, total = 0, len(nums) - 1, 0
    while left < right:
        front, back = str(nums[left]), str(nums[right])
        joined = front + back
        total += int(joined)
        left += 1
        right -= 1
    if left == right:  # one number is left, with no partner
        total += nums[left]
    return total
