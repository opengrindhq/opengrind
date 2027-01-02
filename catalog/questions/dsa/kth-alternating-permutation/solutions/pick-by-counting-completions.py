from math import factorial


def kth_alternating_permutation(n: int, k: int) -> list:
    factorials = [factorial(i) for i in range(n + 1)]

    def arrangements(odds, evens, start_odd):
        # Alternating ways to place these numbers, starting odd when start_odd is True and even otherwise.
        length = odds + evens
        if length == 0:
            return 1
        first, second = (odds, evens) if start_odd else (evens, odds)
        if first != (length + 1) // 2 or second != length // 2:
            return 0
        return factorials[odds] * factorials[evens]

    odds_left, evens_left = (n + 1) // 2, n // 2
    # An odd n can only start odd, so one of these is 0. An even n can start either way.
    total = arrangements(odds_left, evens_left, True) + arrangements(odds_left, evens_left, False)
    if k > total:
        return []
    remaining = list(range(1, n + 1))
    result = []
    previous = None
    for _ in range(n):
        for x in remaining:
            parity = x % 2
            if parity == previous:
                continue
            # Put x here: these numbers are left, and the next one must have the other parity.
            odds_after, evens_after = odds_left - parity, evens_left - (1 - parity)
            count = arrangements(odds_after, evens_after, parity == 0)  # ways to finish after x
            if k <= count:
                result.append(x)
                remaining.remove(x)
                previous = parity
                if parity:
                    odds_left -= 1
                else:
                    evens_left -= 1
                break
            k -= count  # pass every permutation that has x here
    return result
