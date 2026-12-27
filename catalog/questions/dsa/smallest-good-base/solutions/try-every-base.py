def smallest_good_base(n: str) -> str:
    limit = int(n)
    for base in range(2, limit):
        rest, all_ones = limit, True
        while rest:
            digit = rest % base
            if digit != 1:
                all_ones = False
                break
            rest //= base
        if all_ones:
            return str(base)
    return str(limit - 1)
