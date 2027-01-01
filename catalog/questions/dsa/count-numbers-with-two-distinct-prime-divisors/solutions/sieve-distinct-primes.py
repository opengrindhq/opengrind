def count_two_prime_divisors(n: int) -> int:
    distinct = [0] * (n + 1)
    for p in range(2, n + 1):
        if distinct[p] == 0:
            for m in range(p, n + 1, p):
                distinct[m] += 1
    answer = 0
    for k in range(1, n + 1):
        if distinct[k] == 2:
            answer += 1
    return answer
