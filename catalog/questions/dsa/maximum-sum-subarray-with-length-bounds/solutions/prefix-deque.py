def max_sum_with_length_bounds(profit: list[int], low: int, high: int) -> int:
    n = len(profit)
    prefix = [0] * (n + 1)
    for k in range(n):
        prefix[k + 1] = prefix[k] + profit[k]
    dq = [0] * (n + 1)
    head = tail = 0
    best = None
    for j in range(low, n + 1):
        i = j - low
        while tail > head and prefix[dq[tail - 1]] >= prefix[i]:
            tail -= 1
        dq[tail] = i
        tail += 1
        while dq[head] < j - high:
            head += 1
        cand = prefix[j] - prefix[dq[head]]
        if best is None or cand > best:
            best = cand
    return best
