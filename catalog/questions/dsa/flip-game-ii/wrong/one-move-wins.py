def can_win(current_state):
    for i in range(len(current_state) - 1):
        if current_state[i] == "+" and current_state[i + 1] == "+":
            nxt = current_state[:i] + "--" + current_state[i + 2 :]
            if "++" not in nxt:
                return True
    return False
