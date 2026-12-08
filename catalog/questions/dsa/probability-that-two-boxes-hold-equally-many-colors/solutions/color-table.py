from math import comb


def get_probability(balls: list[int]) -> float:
    total = sum(balls)
    n = total // 2
    # ways[(taken, colors in box one, colors in box two)]: weighted ways to fill box one with `taken` balls so far.
    ways = {(0, 0, 0): 1}
    for count in balls:
        nxt = {}
        for (taken, d1, d2), w in ways.items():
            for c in range(count + 1):
                if taken + c > n:
                    break
                key = (taken + c, d1 + (c > 0), d2 + (count - c > 0))
                nxt[key] = nxt.get(key, 0) + w * comb(count, c)
        ways = nxt
    same = sum(w for (taken, d1, d2), w in ways.items() if taken == n and d1 == d2)
    return same / comb(total, n)
