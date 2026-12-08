from collections import Counter


def dominant_of(part):
    if not part:
        return None
    value, count = Counter(part).most_common(1)[0]
    return value if 2 * count > len(part) else None


def minimum_index(nums):
    for i in range(len(nums) - 1):
        left = dominant_of(nums[: i + 1])
        right = dominant_of(nums[i + 1 :])
        if left is not None and left == right:
            return i
    return -1
