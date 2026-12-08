def jumping_numbers(n: int) -> list[int]:
    # Wrong on purpose: treats 9 and 0 as neighbours, as if the digits sat on a circle.
    result = []
    for x in range(n + 1):
        s = str(x)
        if all(abs(int(a) - int(b)) == 1 or {a, b} == {'0', '9'} for a, b in zip(s, s[1:])):
            result.append(x)
    return result
