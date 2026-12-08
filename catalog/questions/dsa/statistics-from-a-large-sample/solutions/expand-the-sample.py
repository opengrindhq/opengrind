def sample_stats(count):
    xs = []
    for v, c in enumerate(count):
        xs.extend([v] * c)
    xs.sort()
    n = len(xs)
    if n % 2 == 1:
        median = xs[n // 2]
    else:
        median = (xs[n // 2 - 1] + xs[n // 2]) / 2
    mode = max(range(len(count)), key=lambda v: count[v])
    return [float(xs[0]), float(xs[-1]), sum(xs) / n, float(median), float(mode)]
