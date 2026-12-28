def score_difference(stones: list[int]) -> int:
    n = len(stones)
    prefix = [0] * n
    total = 0
    for i, value in enumerate(stones):
        total += value
        prefix[i] = total
    best = prefix[n - 1]  # take everything: the other player has no move left
    for k in range(n - 2, 0, -1):
        theirs = best  # cut at k, and the best of the later cuts is the other player's
        worth = prefix[k] - theirs
        best = max(best, worth)
    return best
