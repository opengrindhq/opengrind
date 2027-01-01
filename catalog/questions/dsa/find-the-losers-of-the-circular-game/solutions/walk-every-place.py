def circular_game_losers(n: int, k: int) -> list[int]:
    caught = [1]
    holder = 1
    turn = 1
    while True:
        places = turn * k
        for _ in range(places):
            holder += 1
            if holder > n:
                holder = 1
        if holder in caught:
            break
        caught.append(holder)
        turn += 1
    return [friend for friend in range(1, n + 1) if friend not in caught]
