def get_max_function_value(receiver: list[int], k: int) -> int:
    best = 0
    for start in range(len(receiver)):
        total = 0
        player = start
        for _ in range(k + 1):
            total += player
            player = receiver[player]
        best = max(best, total)
    return best
