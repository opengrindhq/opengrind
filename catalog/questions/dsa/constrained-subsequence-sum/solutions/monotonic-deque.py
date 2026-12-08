from collections import deque


def constrained_subset_sum(nums: list[int], k: int) -> int:
    best_ending = [0] * len(nums)
    # Positions whose best sums decrease from front to back; the front is the best pick still in reach.
    window = deque()
    answer = nums[0]
    for i, value in enumerate(nums):
        while window and window[0] < i - k:
            window.popleft()
        # Carrying a negative sum never helps, so the carry is at least zero.
        carried = max(0, best_ending[window[0]]) if window else 0
        best_ending[i] = value + carried
        answer = max(answer, best_ending[i])
        while window and best_ending[window[-1]] <= best_ending[i]:
            window.pop()
        window.append(i)
    return answer
