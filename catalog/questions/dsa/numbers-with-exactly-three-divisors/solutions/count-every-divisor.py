def numbers_with_three_divisors(n: int) -> list[int]:
    result = []
    for k in range(1, n + 1):
        divisors = [d for d in range(1, k + 1) if k % d == 0]
        count = len(divisors)
        if count == 3:
            result.append(k)
    return result
