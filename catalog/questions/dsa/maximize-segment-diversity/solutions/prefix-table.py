def max_diversity(values: list[int], k: int) -> int:
    n = len(values)
    # distinct[start][i] is the number of different values in values[start:i].
    distinct = [[0] * (n + 1) for _ in range(n + 1)]
    for start in range(n):
        seen = set()
        for i in range(start + 1, n + 1):
            value = values[i - 1]
            seen.add(value)
            score = len(seen)
            distinct[start][i] = score
    # best[i] is the best total for the first i values, or -1 if they can't be split into the parts so far.
    best = [0] + [-1] * n
    for part in range(1, k + 1):
        fewer, best = best, [-1] * (n + 1)  # fewer: the same totals with one part fewer
        for i in range(1, n + 1):
            # The newest part is values[start:i]. Position start of each list is for one such start.
            before = fewer[:i]
            own = [distinct[start][i] for start in range(i)]
            total = [b + o if b >= 0 else -1 for b, o in zip(before, own)]
            best[i] = max(total)
            start = total.index(best[i])  # where the newest part starts in the best split
    return best[n]
