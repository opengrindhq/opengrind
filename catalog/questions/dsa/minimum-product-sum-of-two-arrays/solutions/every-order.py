from itertools import permutations


def min_product_sum(a: list[int], b: list[int]) -> int:
    best = None
    for order in permutations(a):
        total = sum(x * y for x, y in zip(order, b))
        if best is None or total < best:
            best = total
    return best
