from collections import deque


def constrained_subset_sum(nums: list[int], k: int) -> int:
    best_ending = []  # best_ending[i]: the largest sum of a valid subsequence whose last pick is i
    window = deque()  # positions still worth carrying from, their best sums decreasing from front to back
    for i, value in enumerate(nums):
        start = max(0, i - k)  # the furthest earlier pick in reach
        while window and window[0] < start:
            expired = window.popleft()  # it is out of reach for good
        # A negative sum is never carried: starting fresh is better.
        carried = max(0, best_ending[window[0]]) if window else 0
        best_ending.append(total := value + carried)
        while window and best_ending[window[-1]] <= total:
            beaten = window.pop()  # no larger than total, and it goes out of reach sooner
        window.append(i)
    return max(best_ending)
