def get_winner(arr: list[int], k: int) -> int:
    champion = arr[0]
    streak = 0
    for i in range(1, len(arr)):
        challenger = arr[i]
        if challenger > champion:
            champion = challenger
            streak = 1  # it has just won the round that made it champion
        else:
            streak += 1
        if streak == k:
            return champion
    # Everyone has been faced, so the champion is the largest number and never loses again.
    return champion
