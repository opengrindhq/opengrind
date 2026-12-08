def jumping_numbers(n: int) -> list[int]:
    result = []
    for x in range(n + 1):
        s = str(x)
        if all(abs(int(a) - int(b)) == 1 for a, b in zip(s, s[1:])):
            result.append(x)
    return result
