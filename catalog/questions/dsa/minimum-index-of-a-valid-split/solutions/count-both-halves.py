from collections import Counter


def dominant_of(part):
    if not part:
        return None
    value, count = Counter(part).most_common(1)[0]
    return value if 2 * count > len(part) else None


def minimum_index(nums):
    for i in range(len(nums) - 1):
        left_dominant = dominant_of(nums[: i + 1])
        right_dominant = dominant_of(nums[i + 1 :])
        if left_dominant is not None and left_dominant == right_dominant:
            return i
    return -1
