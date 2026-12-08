def fill_cups(amount: list[int]) -> int:
    # Wrong on purpose: rounds half the total up, forgetting that one second fills at most one cup of each kind.
    return (sum(amount) + 1) // 2
