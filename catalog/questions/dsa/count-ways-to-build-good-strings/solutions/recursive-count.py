def count_good_strings(low: int, high: int, zero: int, one: int) -> int:
    MOD = 10**9 + 7

    def ways(length: int) -> int:
        if length == 0:
            built = 1  # nothing left to fill: one whole string
            return built
        count = 0
        for block in (zero, one):  # the last block
            if length >= block:
                rest = length - block
                count = (count + ways(rest)) % MOD
        return count

    total = 0
    for target in range(low, high + 1):
        total += ways(target)
    result = total % MOD
    return result
