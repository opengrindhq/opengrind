def circular_game_losers(n: int, k: int) -> list[int]:
    received = [False] * n  # position 0 is friend 1
    pos = 0
    received[pos] = True
    turn = 1
    while True:
        places = turn * k
        landing = pos + places
        pos = landing % n  # drop the whole laps
        if received[pos]:
            break
        received[pos] = True
        turn += 1
    return [i + 1 for i in range(n) if not received[i]]
