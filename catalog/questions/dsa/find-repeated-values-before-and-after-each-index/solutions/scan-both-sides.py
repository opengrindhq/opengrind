def repeat_flags(nums: list[int]) -> list[str]:
    n = len(nums)
    after = ['0'] * n
    before = ['0'] * n
    for i in range(n):
        right = i + 1
        while right < n and nums[right] != nums[i]:
            right += 1
        if right < n:
            after[i] = '1'
        left = i - 1
        while left >= 0 and nums[left] != nums[i]:
            left -= 1
        if left >= 0:
            before[i] = '1'
    return [''.join(after), ''.join(before)]
