from collections import deque


def shortest_subarray(nums: list[int], k: int) -> int:
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    best = len(nums) + 1
    # Indexes into prefix, with increasing prefix values from front to back.
    candidates = deque()
    for j, total in enumerate(prefix):
        while candidates and total - prefix[candidates[0]] >= k:
            best = min(best, j - candidates.popleft())
        while candidates and prefix[candidates[-1]] >= total:
            candidates.pop()
        candidates.append(j)
    return best if best <= len(nums) else -1
