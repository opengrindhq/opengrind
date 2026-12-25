def self_dividing_numbers(left: int, right: int) -> list[int]:
    result = []
    for n in range(left, right + 1):
        ok = True
        m = n  # the part of n whose digits are still to be tested
        while m > 0 and ok:
            d = m % 10
            if d == 0:
                ok = False  # nothing can be divided by zero
            else:
                r = n % d  # divide all of n, not what is left in m
                if r != 0:
                    ok = False
            m //= 10
        if ok:
            result.append(n)
    return result
