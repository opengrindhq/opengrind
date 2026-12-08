def get_winner(arr: list[int], k: int) -> int:
    a = list(arr)
    wins = 0
    while wins < k and wins < len(arr):
        if a[0] > a[1]:
            wins += 1
            loser = a.pop(1)
            a.append(loser)
        else:
            wins = 1
            loser = a.pop(0)
            a.append(loser)
    return a[0]
