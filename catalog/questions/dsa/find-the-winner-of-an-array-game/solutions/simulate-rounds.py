def get_winner(arr: list[int], k: int) -> int:
    line = list(arr)
    streak = 0
    # n wins in a row means the champion has beaten every other number, so it is the largest.
    while streak < k and streak < len(arr):
        champion, challenger = line[0], line[1]
        if champion > challenger:
            streak += 1
            loser = line.pop(1)
        else:
            streak = 1
            loser = line.pop(0)
        line.append(loser)
    return line[0]
