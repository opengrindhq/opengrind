def can_win(current_state):
    pairs = sum(
        1
        for i in range(len(current_state) - 1)
        if current_state[i] == "+" and current_state[i + 1] == "+"
    )
    return pairs % 2 == 1
