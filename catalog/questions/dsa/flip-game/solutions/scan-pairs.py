def generate_possible_next_states(current_state):
    states = []
    for i in range(len(current_state) - 1):
        if current_state[i] == "+" and current_state[i + 1] == "+":
            states.append(current_state[:i] + "--" + current_state[i + 2:])
    return states
