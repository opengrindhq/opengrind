def minimize_set(divisor1: int, divisor2: int, unique_cnt1: int, unique_cnt2: int) -> int:
    limit = 0
    only1 = only2 = either = 0  # numbers up to limit that only list 1, only list 2, or either list can hold
    while True:
        limit += 1
        if limit % divisor1 != 0 and limit % divisor2 != 0:
            either += 1
        elif limit % divisor1 != 0:
            only1 += 1
        elif limit % divisor2 != 0:
            only2 += 1
        missing1 = max(0, unique_cnt1 - only1)
        missing2 = max(0, unique_cnt2 - only2)
        missing = missing1 + missing2
        if missing <= either:
            return limit
