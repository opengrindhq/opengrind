def sample_stats(count):
    count = {v: c for v, c in enumerate(count) if c > 0}  # only the values that appear
    xs = []
    for v in count:
        copies = count[v]
        xs.extend([v] * copies)
    xs.sort()
    n = len(xs)
    if n % 2 == 1:
        median = xs[n // 2]
    else:
        low, high = xs[n // 2 - 1], xs[n // 2]
        median = (low + high) / 2
    mean = sum(xs) / n
    mode = max(count, key=lambda v: count[v])
    return [float(xs[0]), float(xs[-1]), mean, float(median), float(mode)]
