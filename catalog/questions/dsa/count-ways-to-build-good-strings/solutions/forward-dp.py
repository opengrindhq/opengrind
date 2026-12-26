def count_good_strings(low: int, high: int, zero: int, one: int) -> int:
    MOD = 10**9 + 7
    ways = [0] * (high + 1)
    ways[0] = 1  # the empty string
    for length in range(1, high + 1):
        # Take off the last block. A block longer than the string adds nothing.
        from_zero = ways[length - zero] if length >= zero else 0
        from_one = ways[length - one] if length >= one else 0
        count = (from_zero + from_one) % MOD
        ways[length] = count
    total = sum(ways[low:high + 1]) % MOD
    return total
