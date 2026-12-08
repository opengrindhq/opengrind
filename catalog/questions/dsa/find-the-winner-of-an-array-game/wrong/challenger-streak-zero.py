def get_winner(arr: list[int], k: int) -> int:
    winner = arr[0]
    streak = 0
    for i in range(1, len(arr)):
        if arr[i] > winner:
            winner = arr[i]
            streak = 0  # Bug: the challenger just won a round, so its streak is 1
        else:
            streak += 1
        if streak == k:
            return winner
    return winner
