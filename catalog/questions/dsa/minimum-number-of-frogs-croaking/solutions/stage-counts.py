def min_number_of_frogs(croak_of_frogs: str) -> int:
    letter_index = {"c": 0, "r": 1, "o": 2, "a": 3, "k": 4}
    # open_calls[s] is how many frogs have printed letter s and are waiting for letter s + 1.
    open_calls = [0, 0, 0, 0]
    total = 0
    busiest = 0
    for ch in croak_of_frogs:
        s = letter_index[ch]
        if s == 0:
            open_calls[0] += 1
            total += 1
        else:
            waiting = open_calls[s - 1]
            if waiting == 0:
                return -1
            open_calls[s - 1] -= 1
            if s < 4:
                open_calls[s] += 1
            else:
                total -= 1
        busiest = max(busiest, total)
    return busiest if total == 0 else -1
