def lexical_order(n: int) -> list[int]:
    out = []
    current = 1
    for _ in range(n):
        out.append(current)
        if current * 10 <= n:
            current *= 10
        else:
            # Back up past trailing nines and past the end of n, then step to the next number.
            while current % 10 == 9 or current >= n:
                current //= 10
            current += 1
    return out
