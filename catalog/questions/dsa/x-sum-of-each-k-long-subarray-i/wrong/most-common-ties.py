from collections import Counter


def find_x_sum(nums: list[int], k: int, x: int) -> list[int]:
    # Wrong on purpose: on a tie, most_common keeps whichever value appeared first in the window.
    answer = []
    for start in range(len(nums) - k + 1):
        counts = Counter(nums[start:start + k])
        answer.append(sum(value * count for value, count in counts.most_common(x)))
    return answer
