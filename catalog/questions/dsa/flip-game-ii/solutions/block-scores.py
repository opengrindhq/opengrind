def can_win(current_state):
    size = len(current_state)
    score = [0, 0]
    for n in range(2, size + 1):
        reachable = set()
        for i in range(n - 1):
            rest = n - 2 - i
            left = score[i]
            right = score[rest]
            together = left ^ right
            reachable.add(together)
        value = 0
        while value in reachable:
            value += 1
        score.append(value)

    total = 0
    block = 0
    for c in current_state:
        if c == "+":
            block += 1
        else:
            worth = score[block]
            total ^= worth
            block = 0
    worth = score[block]
    total ^= worth
    return total != 0
