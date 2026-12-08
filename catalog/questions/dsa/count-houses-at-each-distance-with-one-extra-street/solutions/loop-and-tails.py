def count_pairs_by_distance(n, x, y):
    a, b = min(x, y), max(x, y)
    if a == b:
        return [2 * (n - k) for k in range(1, n + 1)]
    loop = b - a + 1
    half = loop // 2
    hang = [a - 1, n - b]
    around = [0] * (half + 1)
    for t in range(1, half + 1):
        around[t] = 2 if 2 * t < loop else 1
    count = [0] * (n + 4)
    for t in range(1, half + 1):
        count[t] += loop if 2 * t < loop else loop // 2
    for size in hang:
        for d in range(1, size + 1):
            count[d] += 1
        diff = [0] * (n + 4)
        for t in range(1, half + 1):
            diff[t + 1] += around[t]
            diff[t + size + 1] -= around[t]
        run = 0
        for k in range(n + 4):
            run += diff[k]
            count[k] += run
        for t in range(1, size):
            count[t] += size - t
    a_hang, b_hang = hang
    diff = [0] * (n + 4)
    for d1 in range(1, a_hang + 1):
        diff[d1 + 2] += 1
        diff[d1 + 2 + b_hang] -= 1
    run = 0
    for k in range(n + 4):
        run += diff[k]
        count[k] += run
    return [2 * count[k] for k in range(1, n + 1)]
