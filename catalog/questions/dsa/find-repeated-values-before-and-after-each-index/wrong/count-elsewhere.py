from collections import Counter


def repeat_flags(nums: list[int]) -> list[str]:
    # Wrong on purpose: counts every copy in the whole list, ignoring which side it is on.
    counts = Counter(nums)
    flags = ''.join('1' if counts[x] > 1 else '0' for x in nums)
    return [flags, flags]
