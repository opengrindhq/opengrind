def good_indices(variables: list[list[int]], target: int) -> list[int]:
    answer = []
    for i, (a, b, c, m) in enumerate(variables):
        # The first power only matters modulo 10, so take the remainder straight away.
        digit = pow(a, b, 10)
        if pow(digit, c, m) == target:
            answer.append(i)
    return answer
