def min_difficulty(job_difficulty: list[int], d: int) -> int:
    # Wrong on purpose: cut where neighbouring jobs differ the most.
    n = len(job_difficulty)
    if n < d:
        return -1
    gaps = sorted(range(n - 1), key=lambda i: -abs(job_difficulty[i + 1] - job_difficulty[i]))
    cuts = sorted(gaps[:d - 1])
    bounds = [0] + [c + 1 for c in cuts] + [n]
    return sum(max(job_difficulty[bounds[k]:bounds[k + 1]]) for k in range(d))
