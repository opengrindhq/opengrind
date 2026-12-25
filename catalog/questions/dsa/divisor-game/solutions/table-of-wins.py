def divisor_game(n: int) -> bool:
    wins = [False] * (n + 1)
    for number in range(2, n + 1):
        for take in range(1, number):
            if number % take == 0:
                left = number - take
                if not wins[left]:
                    wins[number] = True
                    break
    return wins[n]
