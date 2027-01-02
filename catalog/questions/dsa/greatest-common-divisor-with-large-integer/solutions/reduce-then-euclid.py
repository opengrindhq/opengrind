def gcd_queries(a: list[int], b: list[str]) -> list[int]:
    answers = []
    for x, digits in zip(a, b):
        r = 0
        for ch in digits:
            value = r * 10 + int(ch)
            r = value % x
        # gcd(x, b) equals gcd(x, r), so Euclid runs on x and r.
        p, q = x, r
        while q:
            p, q = q, p % q
        answers.append(p)
    return answers
