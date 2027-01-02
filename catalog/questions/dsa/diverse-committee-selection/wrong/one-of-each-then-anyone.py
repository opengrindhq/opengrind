def count_committees(men: int, women: int) -> int:
    # Wrong on purpose: one man, one woman, then anyone left. Every mixed trio is counted twice.
    return men * women * max(0, men + women - 2)
