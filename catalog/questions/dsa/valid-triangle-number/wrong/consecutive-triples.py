def triangle_number(nums: list[int]) -> int:
    # Wrong on purpose: only neighbours in sorted order are checked.
    s = sorted(nums)
    count = 0
    for i in range(len(s) - 2):
        if s[i] + s[i + 1] > s[i + 2]:
            count += 1
    return count
