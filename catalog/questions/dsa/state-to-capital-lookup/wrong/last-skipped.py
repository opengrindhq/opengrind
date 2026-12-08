def capital_of(states: list[str], capitals: list[str], state: str) -> str:
    # Wrong on purpose: the loop stops one position early and never checks the last state.
    for i in range(len(states) - 1):
        if states[i] == state:
            return capitals[i]
    return ''
