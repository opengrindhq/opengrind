def good_indices(variables: list[list[int]], target: int) -> list[int]:
    answer = []
    for i, (a, b, c, m) in enumerate(variables):
        digit = pow_mod(a, b, 10)
        value = pow_mod(digit, c, m)
        if value == target:
            answer.append(i)
    return answer


def pow_mod(base: int, exp: int, mod: int) -> int:
    """Multiply exp copies of base by pairing them up, keeping only remainders by mod."""
    result = 1 % mod
    base %= mod
    while exp > 0:
        if exp & 1:  # an odd count leaves one copy without a partner
            product = result * base
            result = product % mod
        square = base * base  # one multiplication works out every pair
        base = square % mod
        exp >>= 1
    return result
