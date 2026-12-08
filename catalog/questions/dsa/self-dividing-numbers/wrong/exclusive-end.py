def self_dividing_numbers(left: int, right: int) -> list[int]:
    # Wrong on purpose: the loop stops before right.
    result = []
    for n in range(left, right):
        ok = True
        m = n
        while m > 0 and ok:
            d = m % 10
            if d == 0 or n % d != 0:
                ok = False
            m //= 10
        if ok:
            result.append(n)
    return result
