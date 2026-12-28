def smallest_divisor(x: int) -> int:
    d = 2
    while d * d <= x:
        if x % d == 0:
            return d
        d += 1
    return x


def smallest_prefix_with_k_primes(queries: list[list[int]]) -> list[int]:
    answers = []
    for a, b, k in queries:
        answer = -1
        found = 0
        for x in range(a, b + 1):
            divisor = smallest_divisor(x)  # x itself when nothing smaller divides it
            if x > 1 and divisor == x:
                found += 1
            if found == k:
                answer = x
                break
        answers.append(answer)
    return answers
