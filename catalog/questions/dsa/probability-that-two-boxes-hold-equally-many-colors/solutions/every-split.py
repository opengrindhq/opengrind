from itertools import product
from math import comb


def get_probability(balls: list[int]) -> float:
    total = sum(balls)
    n = total // 2
    same = 0
    for choice in product(*(range(b + 1) for b in balls)):
        if sum(choice) != n:
            continue
        ways = 1
        box_one = 0
        box_two = 0
        for c, b in zip(choice, balls):
            ways *= comb(b, c)
            box_one += c > 0
            box_two += b - c > 0
        if box_one == box_two:
            same += ways
    return same / comb(total, n)
