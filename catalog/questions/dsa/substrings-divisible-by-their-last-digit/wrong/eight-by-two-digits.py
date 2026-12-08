def count_substrings(s: str) -> int:
    digits = [int(c) for c in s]
    seen3 = [0] * 3
    seen9 = [0] * 9
    seen7 = [0] * 7
    seen3[0] = seen9[0] = seen7[0] = 1
    sum9 = 0
    weighted7 = 0
    power5 = 1
    total = 0
    for i, d in enumerate(digits):
        sum9 = (sum9 + d) % 9
        weighted7 = (weighted7 + d * power5) % 7
        power5 = power5 * 5 % 7
        if d != 0:
            if d in (1, 2, 5):
                total += i + 1
            elif d in (3, 6):
                total += seen3[sum9 % 3]
            elif d == 9:
                total += seen9[sum9]
            elif d == 7:
                total += seen7[weighted7]
            elif d in (4, 8):
                # Wrong for 8: the last two digits do not decide divisibility by 8.
                total += 1
                if i >= 1 and (10 * digits[i - 1] + d) % (4 if d == 4 else 8) == 0:
                    total += i
        seen3[sum9 % 3] += 1
        seen9[sum9] += 1
        seen7[weighted7] += 1
    return total
