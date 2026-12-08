def max_value_of_coins(piles: list[list[int]], k: int) -> int:
    # Wrong on purpose: repeatedly take the run of top coins with the best average value per coin.
    taken = [0] * len(piles)
    total = 0
    left = k
    while left > 0:
        best = None  # (average as a fraction, stack, length)
        for i, pile in enumerate(piles):
            run = 0
            for length in range(1, min(len(pile) - taken[i], left) + 1):
                run += pile[taken[i] + length - 1]
                if best is None or run * best[2] > best[0] * length:
                    best = (run, i, length)
        total += best[0]
        taken[best[1]] += best[2]
        left -= best[2]
    return total
