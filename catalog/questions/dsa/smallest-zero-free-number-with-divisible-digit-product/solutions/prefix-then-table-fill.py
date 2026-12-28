def smallest_number(num: str, t: int) -> str:
    need = {}
    rest = t
    for p in (2, 3, 5, 7):
        count = 0
        while rest % p == 0:
            rest //= p
            count += 1
        need[p] = count
    if rest != 1:
        return "-1"
    twos, threes, fives, sevens = need[2], need[3], need[5], need[7]

    # Powers of 2 and 3 that each digit supplies. Digits 5 and 7 supply only themselves.
    exp2 = {0: 0, 1: 0, 2: 1, 3: 0, 4: 2, 5: 0, 6: 1, 7: 0, 8: 3, 9: 0}
    exp3 = {0: 0, 1: 0, 2: 0, 3: 1, 4: 0, 5: 0, 6: 1, 7: 0, 8: 0, 9: 2}
    # best[x][y]: the shortest sorted digit string from 2, 3, 4, 6, 8, 9 that supplies x twos and y threes.
    best = [[""] * (threes + 1) for _ in range(twos + 1)]
    for x in range(twos + 1):
        for y in range(threes + 1):
            if x == 0 and y == 0:
                continue
            # The digits that supply something still missing.
            helpers = [d for d in (2, 3, 4, 6, 8, 9) if (x and exp2[d]) or (y and exp3[d])]
            # The best string for what each one leaves, then the two together.
            rests = [best[max(0, x - exp2[d])][max(0, y - exp3[d])] for d in helpers]
            options = ["".join(sorted(left + str(d))) for d, left in zip(helpers, rests)]
            choice = min(options, key=lambda s: (len(s), s))
            best[x][y] = choice

    length = len(num)
    got2, got3, got5, got7, zero_free = [0], [0], [0], [0], [True]
    for ch in num:
        g = int(ch)
        got2.append(got2[-1] + exp2[g])
        got3.append(got3[-1] + exp3[g])
        got5.append(got5[-1] + (g == 5))
        got7.append(got7[-1] + (g == 7))
        zero_free.append(zero_free[-1] and g != 0)

    def fill(m, base, f5, f7):
        # Ones first, then the digits that do the work in ascending order: the smallest m-digit string.
        digits = base + "5" * f5 + "7" * f7
        return "1" * (m - len(digits)) + "".join(sorted(digits))

    if zero_free[length] and got2[length] >= twos and got3[length] >= threes and got5[length] >= fives and got7[length] >= sevens:
        return num
    # Same length first: the longest kept prefix gives the smallest answer.
    for i in range(length - 1, -1, -1):
        if not zero_free[i]:
            continue
        room = length - i - 1
        for d in range(int(num[i]) + 1, 10):
            left2 = max(0, twos - got2[i] - exp2[d])
            left3 = max(0, threes - got3[i] - exp3[d])
            left5 = max(0, fives - got5[i] - (d == 5))
            left7 = max(0, sevens - got7[i] - (d == 7))
            base = best[left2][left3]
            needed = len(base) + left5 + left7
            if needed <= room:
                return num[:i] + str(d) + fill(room, base, left5, left7)
    # Otherwise the answer is longer than num.
    base = best[twos][threes]
    size = max(length + 1, len(base) + fives + sevens)
    return fill(size, base, fives, sevens)
