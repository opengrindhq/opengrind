def maximum_requests(n: int, requests: list[list[int]]) -> int:
    m = len(requests)
    best = 0
    for mask in range(1 << m):
        balance = [0] * n
        granted = 0
        for i in range(m):
            if mask >> i & 1:
                origin, target = requests[i]
                balance[origin] -= 1
                balance[target] += 1
                granted += 1
        if not any(balance) and granted > best:
            best = granted
    return best
