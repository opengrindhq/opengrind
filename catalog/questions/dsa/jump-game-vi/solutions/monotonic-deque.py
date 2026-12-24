from collections import deque


def max_result(nums: list[int], k: int) -> int:
    best = [nums[0]]  # best[i]: the largest score of a walk that lands on i
    candidates = deque([0])  # positions still worth jumping from, their scores decreasing from front to back
    for i in range(1, len(nums)):
        start = max(0, i - k)  # the furthest position that can jump to i
        if candidates[0] < start:
            expired = candidates.popleft()  # it is out of reach for good
        source = candidates[0]  # the front holds the best score in reach
        best.append(total := nums[i] + best[source])
        while candidates and best[candidates[-1]] <= total:
            beaten = candidates.pop()  # no larger than total, and it goes out of reach sooner
        candidates.append(i)
    return best[-1]
