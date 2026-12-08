def count_substrings(s: str) -> int:
    digits = [int(c) for c in s]
    # seen3, seen9, seen7 count the earlier prefixes (including the empty one) by their residue.
    seen3 = [0] * 3
    seen9 = [0] * 9
    seen7 = [0] * 7
    seen3[0] = seen9[0] = seen7[0] = 1
    sum9 = 0  # digit sum so far, modulo 9
    weighted7 = 0  # sum of digit * 5^index so far, modulo 7; 5 is the inverse of 10 modulo 7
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
            elif d == 4:
                total += 1
                if i >= 1 and (10 * digits[i - 1] + d) % 4 == 0:
                    total += i
            else:  # d == 8
                total += 1
                if i >= 1 and (10 * digits[i - 1] + d) % 8 == 0:
                    total += 1
                if i >= 2 and (100 * digits[i - 2] + 10 * digits[i - 1] + d) % 8 == 0:
                    total += i - 1
        seen3[sum9 % 3] += 1
        seen9[sum9] += 1
        seen7[weighted7] += 1
    return total
