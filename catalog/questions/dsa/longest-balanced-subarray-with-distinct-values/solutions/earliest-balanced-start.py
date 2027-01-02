from collections import deque


def longest_balanced(nums: list[list[int]]) -> int:
    starts = {(0, 0): deque([0])}
    last = {}
    counts = [0, 0, 0]
    low = 0
    best = 0
    for r, (cat, val) in enumerate(nums):
        if val in last:
            earlier = last[val]
            low = max(low, earlier + 1)
        last[val] = r
        counts[cat] += 1
        end = r + 1
        gaps = (counts[1] - counts[0], counts[2] - counts[0])
        same = starts.setdefault(gaps, deque())
        while same and same[0] < low:
            same.popleft()
        length = 0
        if same:
            start = same[0]
            length = end - start
            best = max(best, length)
        same.append(end)
    return best
