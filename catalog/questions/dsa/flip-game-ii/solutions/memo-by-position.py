def can_win(current_state):
    memo = {}

    def first_wins(state):
        if state in memo:
            return memo[state]
        result = False
        for i in range(len(state) - 1):
            if state[i] == "+" and state[i + 1] == "+":
                nxt = state[:i] + "--" + state[i + 2 :]
                if not first_wins(nxt):
                    result = True
                    break
        memo[state] = result
        return result

    return first_wins(current_state)
