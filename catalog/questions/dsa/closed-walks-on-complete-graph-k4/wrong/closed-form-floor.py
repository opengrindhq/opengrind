def count_closed_walks(n: int) -> int:
    # Wrong on purpose: uses the closed form but rounds down instead of handling the sign term.
    return (3 ** n // 4) % 1000000007
