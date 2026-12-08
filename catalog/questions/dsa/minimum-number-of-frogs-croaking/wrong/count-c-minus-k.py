def min_number_of_frogs(croak_of_frogs: str) -> int:
    # Wrong on purpose: counts open calls by c and k alone, so the letters in between are never checked.
    open_calls = 0
    busiest = 0
    for ch in croak_of_frogs:
        if ch == "c":
            open_calls += 1
        elif ch == "k":
            open_calls -= 1
        busiest = max(busiest, open_calls)
    return busiest if open_calls == 0 else -1
