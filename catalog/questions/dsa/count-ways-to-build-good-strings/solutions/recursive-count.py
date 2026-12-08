def count_good_strings(low: int, high: int, zero: int, one: int) -> int:
    MOD = 10**9 + 7

    def ways(length: int) -> int:
        if length == 0:
            return 1
        total = 0
        if length >= zero:
            total += ways(length - zero)
        if length >= one:
            total += ways(length - one)
        return total

    return sum(ways(length) for length in range(low, high + 1)) % MOD
