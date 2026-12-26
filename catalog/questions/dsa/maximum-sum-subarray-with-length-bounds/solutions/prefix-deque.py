def max_sum_with_length_bounds(profit: list[int], low: int, high: int) -> int:
    n = len(profit)
    prefix = [0] * (n + 1)  # prefix[k]: the total of the first k days
    for k in range(n):
        prefix[k + 1] = prefix[k] + profit[k]
    dq = [0] * (n + 1)  # the queue of starts is dq[head:tail]
    head = tail = 0
    best = None
    for j in range(low, n + 1):
        i = j - low
        while tail > head and prefix[dq[tail - 1]] >= prefix[i]:
            tail -= 1
            beaten = dq[tail]  # start i is newer, and its total is no bigger
        dq[tail] = i
        tail += 1
        oldest = j - high
        while dq[head] < oldest:
            head += 1
            expired = dq[head - 1]  # its run would be too long from now on
        front = dq[head]
        length = j - front  # the run's length, always from low to high
        total = prefix[j] - prefix[front]
        if best is None or total > best:
            best = total
    return best
