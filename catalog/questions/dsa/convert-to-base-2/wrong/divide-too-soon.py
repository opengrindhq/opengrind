def base_neg2(n: int) -> str:
    # Wrong on purpose: it divides n itself, without taking the last digit off first, so an odd n gets rounded.
    if n == 0:
        return "0"
    digits = []
    while n != 0:
        bit = n & 1
        digits.append(str(bit))
        n = int(n / -2)
    return "".join(reversed(digits))
