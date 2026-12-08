from itertools import product
from math import comb


def get_probability(balls: list[int]) -> float:
    total = sum(balls)
    n = total // 2
    same = 0
    for choice in product(*(range(b + 1) for b in balls)):
        if sum(choice) != n:
            continue
        box_one = sum(1 for c in choice if c > 0)
        box_two = sum(1 for c, b in zip(choice, balls) if b - c > 0)
        if box_one == box_two:
            same += 1
    return same / comb(total, n)
