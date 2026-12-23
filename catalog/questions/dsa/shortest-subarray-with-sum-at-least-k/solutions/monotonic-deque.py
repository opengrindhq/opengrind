from collections import deque


def shortest_subarray(nums: list[int], k: int) -> int:
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    best = len(nums) + 1
    # Indexes into prefix, with increasing prefix values from front to back.
    candidates = deque()
    for j, total in enumerate(prefix):
        # A run ending here reaches k when the total before it is at most this.
        limit = total - k
        while candidates and prefix[candidates[0]] <= limit:
            length = j - candidates[0]
            best = min(best, length)
            finished = candidates.popleft()
        while candidates and prefix[candidates[-1]] >= total:
            beaten = candidates.pop()
        candidates.append(j)
    return best if best <= len(nums) else -1
