def get_max_function_value(receiver: list[int], k: int) -> int:
    best = 0
    for start in range(len(receiver)):
        player = start
        total = start  # the starting player holds the ball first
        for step in range(1, k + 1):
            passer = player
            player = receiver[passer]
            total += player
        best = max(best, total)
    return best
