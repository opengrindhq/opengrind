MOD = 10**9 + 7


def num_of_arrays(n: int, m: int, k: int) -> int:
    def extend(placed: int, best: int, raises: int) -> int:
        if placed == n:
            return 1 if raises == k else 0
        count = 0
        for value in range(1, m + 1):
            if value > best:
                count += extend(placed + 1, value, raises + 1)  # a new best
            else:
                count += extend(placed + 1, best, raises)  # a tie or smaller: nothing changes
        return count % MOD

    return extend(0, 0, 0)
