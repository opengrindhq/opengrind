def punishment_number(n):
    # Wrong on purpose: adds up the digits of each square, as if every piece were a single digit.
    total = 0
    for i in range(1, n + 1):
        if sum(int(d) for d in str(i * i)) == i:
            total += i * i
    return total
