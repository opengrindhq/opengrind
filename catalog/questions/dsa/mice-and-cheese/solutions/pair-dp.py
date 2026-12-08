def mice_and_cheese(reward1: list[int], reward2: list[int], k: int) -> int:
    NEG = -10**18
    # best[j]: the best total so far when exactly j cheeses went to the first mouse.
    best = [0] + [NEG] * k
    for a, b in zip(reward1, reward2):
        for j in range(k, -1, -1):
            first = best[j - 1] + a if j > 0 else NEG
            second = best[j] + b
            best[j] = max(first, second)
    return best[k]
