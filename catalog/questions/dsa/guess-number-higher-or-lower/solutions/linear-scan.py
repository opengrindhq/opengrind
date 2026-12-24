def guess_number(n):
    for num in range(1, n + 1):
        reply = guess(num)
        if reply == 0:
            return num
