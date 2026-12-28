from itertools import product
from math import comb


def get_probability(balls: list[int]) -> float:
    total = sum(balls)
    n = total // 2
    same = 0
    for choice in product(*(range(count + 1) for count in balls)):
        taken = sum(choice)
        if taken != n:
            continue
        ways = 1
        d1 = 0
        d2 = 0
        for c, count in zip(choice, balls):
            ways *= comb(count, c)
            d1 += c > 0
            d2 += count - c > 0
        if d1 == d2:
            same += ways
    return same / comb(total, n)
