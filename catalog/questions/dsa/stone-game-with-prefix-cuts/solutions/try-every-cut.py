def score_difference(stones: list[int]) -> int:
    n = len(stones)
    prefix = [0] * n
    total = 0
    for i, value in enumerate(stones):
        total += value
        prefix[i] = total
    # lead[last]: how far ahead the player to move finishes when stones 0..last are already one merged stone.
    lead = [0] * n
    for last in range(n - 2, -1, -1):
        nearest = last + 1
        k = n - 1
        best = prefix[k]  # take everything: the other player has no move left
        while k > nearest:
            k -= 1
            worth = prefix[k] - lead[k]
            best = max(best, worth)
        lead[last] = best
    return lead[0]
