def good_indices(variables: list[list[int]], target: int) -> list[int]:
    # Wrong on purpose: shrinks the first exponent to its remainder mod 10, which only holds for small exponents.
    answer = []
    for i, (a, b, c, m) in enumerate(variables):
        digit = pow(a, b % 10, 10)
        if pow(digit, c, m) == target:
            answer.append(i)
    return answer
