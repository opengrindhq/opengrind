def repeat_flags(nums: list[int]) -> list[str]:
    n = len(nums)
    after = ['0'] * n
    before = ['0'] * n
    seen = set()
    for i in range(n - 1, -1, -1):
        if nums[i] in seen:
            after[i] = '1'
        seen.add(nums[i])
    seen = set()
    for i in range(n):
        if nums[i] in seen:
            before[i] = '1'
        seen.add(nums[i])
    return [''.join(after), ''.join(before)]
