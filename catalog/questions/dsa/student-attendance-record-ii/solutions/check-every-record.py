from itertools import product


def check_record(n: int) -> int:
    MOD = 10**9 + 7
    count = 0
    for letters in product("APL", repeat=n):
        record = "".join(letters)
        if record.count("A") < 2 and "LLL" not in record:
            count += 1
    return count % MOD
