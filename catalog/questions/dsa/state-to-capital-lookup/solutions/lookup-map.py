def capital_of(states: list[str], capitals: list[str], state: str) -> str:
    lookup = {}
    for i in range(len(states)):
        lookup[states[i]] = capitals[i]
    capital = lookup[state]
    return capital
