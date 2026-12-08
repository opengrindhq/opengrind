def capital_of(states: list[str], capitals: list[str], state: str) -> str:
    lookup = dict(zip(states, capitals))
    return lookup[state]
