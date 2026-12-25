def count_closed_walks(n: int) -> int:
    # Wrong on purpose: takes a quarter of all the walks and rounds down, which is one short when n is even.
    return (3 ** n // 4) % 1000000007
