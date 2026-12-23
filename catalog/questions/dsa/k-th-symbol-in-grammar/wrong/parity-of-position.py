def kth_grammar(n: int, k: int) -> int:
    # Wrong on purpose: looks only at the last step, and never at the symbol above.
    return (k - 1) % 2
