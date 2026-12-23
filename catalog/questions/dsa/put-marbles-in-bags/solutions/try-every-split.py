from itertools import combinations


def put_marbles(weights: list[int], k: int) -> int:
    n = len(weights)
    highest = lowest = None
    # Every way to choose k - 1 cuts. A cut at i falls between marble i and marble i + 1.
    for cuts in combinations(range(n - 1), k - 1):
        firsts = [0] + [cut + 1 for cut in cuts]  # where each piece starts
        lasts = [*cuts, n - 1]  # where each piece ends
        first_sum = sum(weights[i] for i in firsts)
        last_sum = sum(weights[i] for i in lasts)
        score = first_sum + last_sum
        if highest is None or score > highest:
            highest = score
        if lowest is None or score < lowest:
            lowest = score
    return highest - lowest
