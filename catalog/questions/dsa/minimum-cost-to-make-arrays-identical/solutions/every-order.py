from itertools import permutations


def min_cost(arr: list[int], brr: list[int], k: int) -> int:
    best = None
    for order in permutations(arr):
        # Leaving arr as it is needs no payment. Any other order takes one rearrangement.
        payment = 0 if list(order) == arr else k
        gaps = [abs(a - b) for a, b in zip(order, brr)]
        gap_total = sum(gaps)
        total = payment + gap_total
        if best is None or total < best:
            best = total
    return best
