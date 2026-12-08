from math import gcd


def find_kth_smallest(coins: list[int], k: int) -> int:
    # Each subset of coins gives one term: its lowest common multiple, with the sign inclusion-exclusion
    # gives it (plus for an odd number of coins, minus for an even number).
    terms = []
    for coin in coins:
        terms += [(coin, 1)] + [(t * coin // gcd(t, coin), -sign) for t, sign in terms]
    high = min(coins) * k
    # A term whose multiple is above the highest limit never adds anything, so drop it.
    terms = [(t, sign) for t, sign in terms if t <= high]

    def count(limit: int) -> int:
        return sum(sign * (limit // t) for t, sign in terms)

    low = 1
    while low < high:
        mid = (low + high) // 2
        if count(mid) >= k:
            high = mid
        else:
            low = mid + 1
    return low
