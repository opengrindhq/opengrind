def mice_and_cheese(reward1: list[int], reward2: list[int], k: int) -> int:
    NEG = -10**18
    # best[j]: the best total so far when exactly j cheeses went to the first mouse.
    best = [0] + [NEG] * k
    for cheese in range(len(reward1)):
        a, b = reward1[cheese], reward2[cheese]
        # Go down through j, so best[j - 1] is still from before this cheese.
        for j in range(k, -1, -1):
            first = best[j - 1] + a if j > 0 else NEG
            second = best[j] + b
            kept = max(first, second)
            best[j] = kept
    return best[k]
