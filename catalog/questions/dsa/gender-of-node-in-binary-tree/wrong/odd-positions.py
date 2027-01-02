def node_gender(n: int, k: int) -> str:
    # Wrong on purpose: guesses from the position alone, ignoring the parent's gender.
    return 'M' if k % 2 == 1 else 'F'
