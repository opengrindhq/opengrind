def guess_number(n):
    for num in range(1, n + 1):
        if guess(num) == 0:
            return num
