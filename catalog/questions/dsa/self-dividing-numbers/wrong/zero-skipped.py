def self_dividing_numbers(left: int, right: int) -> list[int]:
    # Wrong on purpose: a zero digit is skipped instead of rejecting the number.
    result = []
    for n in range(left, right + 1):
        ok = True
        for ch in str(n):
            d = int(ch)
            if d != 0 and n % d != 0:
                ok = False
        if ok:
            result.append(n)
    return result
