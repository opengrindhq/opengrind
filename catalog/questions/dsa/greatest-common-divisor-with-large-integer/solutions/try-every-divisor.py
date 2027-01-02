def remainder(digits: str, d: int) -> int:
    r = 0
    for ch in digits:
        value = r * 10 + int(ch)
        r = value % d
    return r


def gcd_queries(a: list[int], b: list[str]) -> list[int]:
    answers = []
    for x, digits in zip(a, b):
        answer = 1
        # The first number that divides both is the largest, since d counts down.
        for d in range(x, 0, -1):
            over = x % d
            if over != 0:
                continue
            left = remainder(digits, d)
            if left == 0:
                answer = d
                break
        answers.append(answer)
    return answers
