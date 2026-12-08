def divisor_game(n: int) -> bool:
    wins = [False] * (n + 1)
    for i in range(2, n + 1):
        for x in range(1, i):
            if i % x == 0 and not wins[i - x]:
                wins[i] = True
                break
    return wins[n]
