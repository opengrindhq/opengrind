from itertools import accumulate


def shift_distance(s: str, t: str, next_cost: list[int], previous_cost: list[int]) -> int:
    # best[a][b]: the cheapest way to turn letter a into letter b, forward or backward around the alphabet.
    best = []
    for a in range(26):
        # forward[d]: total cost of d forward shifts from a. backward[e]: total cost of e backward shifts from a.
        forward = list(accumulate([next_cost[(a + step) % 26] for step in range(25)], initial=0))
        backward = list(accumulate([previous_cost[(a - step) % 26] for step in range(25)], initial=0))
        best.append([min(forward[(b - a) % 26], backward[(a - b) % 26]) for b in range(26)])

    total = 0
    for i in range(len(s)):
        a = ord(s[i]) - 97
        b = ord(t[i]) - 97
        total += best[a][b]
    return total
