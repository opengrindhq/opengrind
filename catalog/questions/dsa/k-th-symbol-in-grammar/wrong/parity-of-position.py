def kth_grammar(n: int, k: int) -> int:
    # Wrong on purpose: ignores the row and looks only at the position.
    return (k - 1) % 2
