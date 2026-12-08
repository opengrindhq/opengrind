def generate_possible_next_states(current_state):
    # Wrong on purpose: returns after the first move it finds.
    for i in range(len(current_state) - 1):
        if current_state[i] == "+" and current_state[i + 1] == "+":
            return [current_state[:i] + "--" + current_state[i + 2:]]
    return []
