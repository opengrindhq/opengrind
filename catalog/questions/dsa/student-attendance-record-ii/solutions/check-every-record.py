from itertools import product


def check_record(n: int) -> int:
    MOD = 10**9 + 7
    count = 0
    # past: the letters of every day but the last
    for letters in product("APL", repeat=n - 1):
        past = "".join(letters)
        kept = []  # the letters the last day may be, after this past
        for today in "APL":
            record = past + today
            if record.count("A") < 2 and "LLL" not in record:
                kept.append(today)
        count += len(kept)
    return count % MOD
