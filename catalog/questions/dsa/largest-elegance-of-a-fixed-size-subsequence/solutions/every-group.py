from itertools import combinations


def find_maximum_elegance(items: list[list[int]], k: int) -> int:
    # Try every group of k items and keep the best elegance. group holds their positions.
    best = 0
    for group in combinations(range(len(items)), k):
        profit = sum(items[i][0] for i in group)
        categories = len({items[i][1] for i in group})
        elegance = profit + categories * categories
        best = max(best, elegance)
    return best
