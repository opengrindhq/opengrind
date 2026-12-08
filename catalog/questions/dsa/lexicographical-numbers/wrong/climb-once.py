def lexical_order(n: int) -> list[int]:
    # Wrong on purpose: at a dead end it drops one digit and stops there, instead of climbing to the next number.
    out = []
    current = 1
    for _ in range(n):
        out.append(current)
        if current * 10 <= n:
            current *= 10
        elif current % 10 != 9 and current + 1 <= n:
            current += 1
        else:
            current //= 10
    return out
