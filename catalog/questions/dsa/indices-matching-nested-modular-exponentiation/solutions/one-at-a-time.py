def good_indices(variables: list[list[int]], target: int) -> list[int]:
    answer = []
    for i, (a, b, c, m) in enumerate(variables):
        digit = pow_mod(a, b, 10)
        value = pow_mod(digit, c, m)
        if value == target:
            answer.append(i)
    return answer


def pow_mod(base: int, exp: int, mod: int) -> int:
    """Multiply exp copies of base, one at a time, keeping only the remainder by mod."""
    result = 1 % mod
    while exp > 0:
        product = result * base
        result = product % mod
        exp -= 1
    return result
