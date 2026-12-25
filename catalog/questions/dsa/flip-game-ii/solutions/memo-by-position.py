def can_win(current_state):
    memo = {}

    def mover_wins(state):
        if state in memo:
            result = memo[state]
            return result
        for i in range(len(state) - 1):
            if state[i] == "+" and state[i + 1] == "+":
                after = state[:i] + "--" + state[i + 2 :]
                other_wins = mover_wins(after)
                if not other_wins:
                    result = True
                    memo[state] = result
                    return result
        result = False
        memo[state] = result
        return result

    return mover_wins(current_state)
