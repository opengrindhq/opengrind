from math import factorial


def kth_alternating_permutation(n: int, k: int) -> list:
    factorials = [factorial(i) for i in range(n + 1)]

    def arrangements(odds, evens, start_odd):
        # Alternating sequences of these numbers; the first one is odd when start_odd is True, even otherwise.
        length = odds + evens
        if length == 0:
            return 1
        first, second = (odds, evens) if start_odd else (evens, odds)
        if first != (length + 1) // 2 or second != length // 2:
            return 0
        return factorials[odds] * factorials[evens]

    odds_left, evens_left = (n + 1) // 2, n // 2
    if k > arrangements(odds_left, evens_left, True) + arrangements(odds_left, evens_left, False):
        return []
    remaining = list(range(1, n + 1))
    result = []
    previous = None
    for _ in range(n):
        for x in remaining:
            parity = x % 2
            if parity == previous:
                continue
            # Completions after placing x: the next number must have the other parity.
            count = arrangements(odds_left - parity, evens_left - (1 - parity), parity == 0)
            if k <= count:
                result.append(x)
                remaining.remove(x)
                previous = parity
                if parity:
                    odds_left -= 1
                else:
                    evens_left -= 1
                break
            k -= count
    return result
