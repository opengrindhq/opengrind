from itertools import combinations


def find_maximum_elegance(items: list[list[int]], k: int) -> int:
    # Try every group of k items and keep the best elegance.
    best = 0
    for group in combinations(items, k):
        profit = sum(p for p, _ in group)
        categories = len({c for _, c in group})
        best = max(best, profit + categories * categories)
    return best
