from collections import Counter


def minimum_operations(nums):
    groups = []
    for part in (nums[0::2], nums[1::2]):
        size = len(part)
        options = []  # (value, how many the group holds, changes to make the whole group that value)
        for value, count in Counter(part).items():
            options.append((value, count, size - count))
        if len(options) < 2:
            options.append((-1, 0, size))  # a new value: every position changes; -1 is never in the array
        groups.append(options)
    result = len(nums)
    for even_value, _, even_changes in groups[0]:
        for odd_value, _, odd_changes in groups[1]:
            changes = even_changes + odd_changes
            if even_value != odd_value:
                result = min(result, changes)
    return result
