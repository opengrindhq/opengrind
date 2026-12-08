def can_win(current_state):
    score = [0] * (len(current_state) + 1)
    for n in range(2, len(current_state) + 1):
        reachable = {score[i] ^ score[n - 2 - i] for i in range(n - 1)}
        value = 0
        while value in reachable:
            value += 1
        score[n] = value

    total = 0
    for block in current_state.split("-"):
        total ^= score[len(block)]
    return total != 0
