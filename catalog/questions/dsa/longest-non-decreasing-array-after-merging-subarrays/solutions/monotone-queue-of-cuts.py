from collections import deque


def longest_nondecreasing_length(nums):
    n = len(nums)
    prefix = [0] * (n + 1)
    for i, v in enumerate(nums):
        prefix[i + 1] = prefix[i] + v
    pieces = [0] * (n + 1)
    last = [0] * (n + 1)
    queue = deque([0])
    for i in range(1, n + 1):
        while len(queue) >= 2 and prefix[queue[1]] + last[queue[1]] <= prefix[i]:
            queue.popleft()
        j = queue[0]
        pieces[i] = pieces[j] + 1
        last[i] = prefix[i] - prefix[j]
        key = prefix[i] + last[i]
        while queue and prefix[queue[-1]] + last[queue[-1]] >= key:
            queue.pop()
        queue.append(i)
    return pieces[n]
