def is_prime(value: int) -> bool:
    if value < 2:
        return False
    d = 2
    while d * d <= value:
        if value % d == 0:
            return False
        d += 1
    return True


def sum_largest_primes(s: str) -> int:
    # Wrong on purpose: remembers the text of each substring, not its value, so 02 and 2 both count.
    texts = []
    values = []
    n = len(s)
    for start in range(n):
        for end in range(start, n):
            text = s[start:end + 1]
            value = int(text)
            if text not in texts and is_prime(value):
                texts.append(text)
                values.append(value)
    top = sorted(values, reverse=True)[:3]
    total = sum(top)
    return total
