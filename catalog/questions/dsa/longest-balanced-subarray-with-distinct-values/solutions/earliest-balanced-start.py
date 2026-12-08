from collections import deque


def longest_balanced(nums: list[list[int]]) -> int:
    balances = {(0, 0): deque([0])}
    last = {}
    counts = [0, 0, 0]
    low = 0
    best = 0
    for r, (cat, val) in enumerate(nums):
        if val in last:
            low = max(low, last[val] + 1)
        last[val] = r
        counts[cat] += 1
        key = (counts[1] - counts[0], counts[2] - counts[0])
        starts = balances.setdefault(key, deque())
        while starts and starts[0] < low:
            starts.popleft()
        if starts:
            best = max(best, r + 1 - starts[0])
        starts.append(r + 1)
    return best
