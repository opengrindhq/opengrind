def prime_index_chars(text: str) -> str:
    n = len(text)
    out = []
    for i in range(2, n):
        d = 2
        while d * d <= i and i % d != 0:
            d += 1
        # The loop passed the square root of i without finding a divisor.
        prime = d * d > i
        if prime:
            out.append(text[i])
    return "".join(out)
