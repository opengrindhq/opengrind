def gcd_queries(a: list[int], b: list[str]) -> list[int]:
    # Wrong on purpose: returns the remainder of b by a, without finishing the gcd.
    answers = []
    for x, digits in zip(a, b):
        r = 0
        for ch in digits:
            r = (r * 10 + int(ch)) % x
        answers.append(r)
    return answers
