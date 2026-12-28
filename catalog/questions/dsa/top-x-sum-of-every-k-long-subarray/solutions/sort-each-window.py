from collections import Counter


def find_x_sum(nums: list[int], k: int, x: int) -> list[int]:
    result = []
    for start in range(len(nums) - k + 1):
        counts = Counter(nums[start:start + k])
        # Highest count first; on equal counts, the bigger value first.
        ranked = sorted(((count, value) for value, count in counts.items()), reverse=True)
        total = sum(count * value for count, value in ranked[:x])
        result.append(total)
    return result
