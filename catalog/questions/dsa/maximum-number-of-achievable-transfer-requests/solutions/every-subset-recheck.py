def maximum_requests(n: int, requests: list[list[int]]) -> int:
    m = len(requests)
    best = 0
    for mask in range(1 << m):  # each bit of mask says whether one request is granted
        balance = [0] * n  # employees arriving minus employees leaving, per building
        granted = 0
        for i in range(m):
            if mask >> i & 1:
                origin, target = requests[i]
                balance[origin] -= 1
                balance[target] += 1
                granted += 1
        even = not any(balance)  # every building is back at zero
        if even:
            best = max(best, granted)
    return best
