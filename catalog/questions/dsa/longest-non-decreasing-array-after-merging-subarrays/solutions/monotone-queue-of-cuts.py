from collections import deque


def longest_nondecreasing_length(nums: list[int]) -> int:
    n = len(nums)
    prefix = [0] * (n + 1)  # prefix[i]: the sum of the first i numbers
    for i, value in enumerate(nums):
        prefix[i + 1] = prefix[i] + value
    blocks = [0] * (n + 1)  # blocks[i]: the most blocks the first i numbers can form
    last = [0] * (n + 1)  # last[i]: the smallest last block that goes with it
    ready = [0] * (n + 1)  # ready[i]: a block may start at cut i once the total reaches this
    queue = deque([0])  # cuts still worth using, their ready totals rising from front to back
    for i in range(1, n + 1):
        total = prefix[i]
        while len(queue) >= 2 and ready[queue[1]] <= total:
            passed = queue.popleft()  # a later cut is ready too, now and from here on
        cut = queue[0]
        blocks[i] = blocks[cut] + 1
        last[i] = total - prefix[cut]
        ready[i] = ready_at = total + last[i]
        while queue and ready[queue[-1]] >= ready_at:
            beaten = queue.pop()  # cut i is later, and ready no later
        queue.append(i)
    return blocks[n]
