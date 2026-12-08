def shift_distance(s: str, t: str, next_cost: list[int], previous_cost: list[int]) -> int:
    # best[a][b]: the cheapest way to turn letter a into letter b, forward or backward around the alphabet.
    best = [[0] * 26 for _ in range(26)]
    for a in range(26):
        forward = [0] * 26   # forward[d]: total cost of d forward shifts from a
        backward = [0] * 26  # backward[e]: total cost of e backward shifts from a
        for step in range(1, 26):
            forward[step] = forward[step - 1] + next_cost[(a + step - 1) % 26]
            backward[step] = backward[step - 1] + previous_cost[(a - step + 1) % 26]
        for b in range(26):
            d = (b - a) % 26
            best[a][b] = min(forward[d], backward[(26 - d) % 26])
    return sum(best[ord(x) - 97][ord(y) - 97] for x, y in zip(s, t))
