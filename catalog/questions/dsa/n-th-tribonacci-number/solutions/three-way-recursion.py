def tribonacci(n: int) -> int:
    if n == 0:
        return 0
    if n <= 2:
        return 1  # terms 1 and 2 are both 1
    third = tribonacci(n - 1)
    second = tribonacci(n - 2)
    first = tribonacci(n - 3)
    total = first + second + third
    return total
