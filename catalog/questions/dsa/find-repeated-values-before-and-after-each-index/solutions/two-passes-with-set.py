def repeat_flags(nums: list[int]) -> list[str]:
    n = len(nums)
    after = ['0'] * n
    before = ['0'] * n
    later = set()
    for i in range(n - 1, -1, -1):
        if nums[i] in later:
            after[i] = '1'
        later.add(nums[i])
    earlier = set()
    for j in range(n):
        if nums[j] in earlier:
            before[j] = '1'
        earlier.add(nums[j])
    return [''.join(after), ''.join(before)]
