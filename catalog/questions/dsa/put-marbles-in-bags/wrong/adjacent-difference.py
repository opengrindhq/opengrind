def put_marbles(weights: list[int], k: int) -> int:
    # Wrong on purpose: scores a cut by the gap between its two marbles instead of their sum.
    if k == 1:
        return 0
    gaps = sorted(abs(weights[i] - weights[i + 1]) for i in range(len(weights) - 1))
    cuts = k - 1
    return sum(gaps[-cuts:]) - sum(gaps[:cuts])
