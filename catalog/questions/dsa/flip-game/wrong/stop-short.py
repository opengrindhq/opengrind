def generate_possible_next_states(current_state):
    # Wrong on purpose: never checks the last pair of signs.
    states = []
    for i in range(len(current_state) - 2):
        if current_state[i] == "+" and current_state[i + 1] == "+":
            states.append(current_state[:i] + "--" + current_state[i + 2:])
    return states
