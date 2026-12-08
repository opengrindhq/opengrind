def maximum_requests(n: int, requests: list[list[int]]) -> int:
    # Wrong on purpose: a request that stays in its building looks like no change, so it is dropped.
    real = [(origin, target) for origin, target in requests if origin != target]
    m = len(real)
    best = 0
    for mask in range(1 << m):
        balance = [0] * n
        granted = 0
        for i in range(m):
            if mask >> i & 1:
                origin, target = real[i]
                balance[origin] -= 1
                balance[target] += 1
                granted += 1
        if not any(balance) and granted > best:
            best = granted
    return best
