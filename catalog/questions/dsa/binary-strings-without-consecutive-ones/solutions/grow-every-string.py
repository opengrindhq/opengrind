def count_binary_strings(n: int) -> int:
    MOD = 10**9 + 7
    strings = ["0", "1"]
    for length in range(2, n + 1):
        with_zero = [s + "0" for s in strings]
        with_one = [s + "1" for s in strings if s[-1] == "0"]
        strings = with_zero + with_one
    return len(strings) % MOD
