def game_of_stones(stones: list[int]) -> list[str]:
    answers = []
    for n in stones:
        # win[m]: does the player to move win from a pile of m stones? The empty pile loses.
        win = [False] * (n + 1)
        for m in range(1, n + 1):
            moves = [1] + list(range(2, m + 1, 2))
            win[m] = any(not win[m - k] for k in moves)
        answers.append('First' if win[n] else 'Second')
    return answers
