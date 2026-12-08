from collections import deque


def max_result(nums: list[int], k: int) -> int:
    # Wrong on purpose: the front of the deque is never dropped when it falls out of reach.
    best = [0] * len(nums)
    best[0] = nums[0]
    candidates = deque([0])
    for i in range(1, len(nums)):
        best[i] = nums[i] + best[candidates[0]]
        while candidates and best[candidates[-1]] <= best[i]:
            candidates.pop()
        candidates.append(i)
    return best[-1]
