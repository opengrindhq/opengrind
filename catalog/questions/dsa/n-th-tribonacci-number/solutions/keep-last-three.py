def tribonacci(n: int) -> int:
    first, second, third = 0, 1, 1  # terms 0, 1 and 2
    for term in range(n):  # first stands on this term
        total = first + second + third
        first = second
        second = third
        third = total
    return first
