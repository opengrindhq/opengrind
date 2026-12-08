def circular_game_losers(n: int, k: int) -> list[int]:
    received = [False] * n
    pos = 0
    received[pos] = True
    turn = 1
    while True:
        pos = (pos + turn * k) % n
        if received[pos]:
            break
        received[pos] = True
        turn += 1
    return [i + 1 for i in range(n) if not received[i]]
