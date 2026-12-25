def punishment_number(n):
    # Wrong on purpose: only tries the whole square and each cut into two pieces.
    total = 0
    for i in range(1, n + 1):
        s = str(i * i)
        if int(s) == i or any(int(s[:k]) + int(s[k:]) == i for k in range(1, len(s))):
            total += i * i
    return total
