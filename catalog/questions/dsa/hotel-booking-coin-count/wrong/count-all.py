def count_coins(queries: list[str]) -> int:
    # Wrong on purpose: every query is counted, including the frees.
    return len(queries)
