def can_win(current_state):
    def mover_wins(state):
        for i in range(len(state) - 1):
            if state[i] == "+" and state[i + 1] == "+":
                after = state[:i] + "--" + state[i + 2 :]
                other_wins = mover_wins(after)
                if not other_wins:
                    result = True
                    return result
        result = False
        return result

    return mover_wins(current_state)
