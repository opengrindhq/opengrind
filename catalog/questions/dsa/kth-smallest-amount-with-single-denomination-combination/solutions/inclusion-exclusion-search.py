from math import gcd


def find_kth_smallest(coins: list[int], k: int) -> int:
    # One term for each group of coins: its least common multiple, and whether it is added or taken away.
    terms = []
    for coin in coins:
        known = len(terms)
        terms.append((coin, 1))
        for i in range(known):
            lcm, sign = terms[i]
            terms.append((lcm // gcd(lcm, coin) * coin, -sign))  # one coin more flips the sign

    low, high = 1, min(coins) * k  # the smallest coin alone makes k amounts by here
    live = [(lcm, sign) for lcm, sign in terms if lcm <= high]  # a larger one never fits

    def count(limit: int) -> int:
        return sum(sign * (limit // lcm) for lcm, sign in live)

    while low < high:
        mid = (low + high) // 2
        reached = count(mid)
        if reached >= k:
            high = mid
        else:
            low = mid + 1
    return low
