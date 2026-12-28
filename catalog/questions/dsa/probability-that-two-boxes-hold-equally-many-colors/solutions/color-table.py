from math import comb


def get_probability(balls: list[int]) -> float:
    total = sum(balls)
    n = total // 2
    # ways[(taken, d1, d2)]: ways to put `taken` balls in box one so far, with d1 colors in box one and d2 in box two.
    ways = {(0, 0, 0): 1}
    for color, count in enumerate(balls):
        nxt = {}
        for (taken, d1, d2), w in ways.items():
            for c in range(count + 1):
                if taken + c > n:
                    break
                picks = comb(count, c)
                added = w * picks
                key = (taken + c, d1 + (c > 0), d2 + (count - c > 0))
                before = nxt.get(key, 0)
                now = before + added
                nxt[key] = now
        ways = nxt
    same = sum(w for (taken, d1, d2), w in ways.items() if taken == n and d1 == d2)
    return same / comb(total, n)
