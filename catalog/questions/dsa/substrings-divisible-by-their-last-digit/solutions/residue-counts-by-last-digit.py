def count_substrings(s: str) -> int:
    digits = [int(c) for c in s]
    # How many earlier prefixes left each remainder by 3, by 9 and by 7. The empty prefix leaves 0.
    seen3 = [1, 0, 0]
    seen9 = [1, 0, 0, 0, 0, 0, 0, 0, 0]
    seen7 = [1, 0, 0, 0, 0, 0, 0]
    sum9 = 0  # digit sum so far, modulo 9
    weighted7 = 0  # sum of digit * weight so far, modulo 7
    power5 = 1  # the next digit's weight: 1, 5, 25, ... modulo 7, since 5 undoes a 10 there
    total = 0
    for i, d in enumerate(digits):
        sum9 = (sum9 + d) % 9
        sum3 = sum9 % 3
        part = d * power5
        weighted7 = (weighted7 + part) % 7
        power5 = power5 * 5 % 7
        starts = 0  # how many substrings that end here count
        if d in (1, 2, 5):
            starts = i + 1
        elif d in (3, 6):
            starts = seen3[sum3]
        elif d == 9:
            starts = seen9[sum9]
        elif d == 7:
            starts = seen7[weighted7]
        elif d == 4:
            starts = 1
            if i >= 1:
                last2 = 10 * digits[i - 1] + d
                if last2 % 4 == 0:
                    starts += i
        elif d == 8:
            starts = 1
            if i >= 1:
                last2 = 10 * digits[i - 1] + d
                if last2 % 8 == 0:
                    starts += 1
                if i >= 2:
                    last3 = 100 * digits[i - 2] + last2
                    if last3 % 8 == 0:
                        starts += i - 1
        total += starts
        seen3[sum3] += 1
        seen9[sum9] += 1
        seen7[weighted7] += 1
    return total
