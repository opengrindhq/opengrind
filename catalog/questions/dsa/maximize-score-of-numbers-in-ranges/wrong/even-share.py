def max_possible_score(start: list[int], d: int) -> int:
    # Wrong on purpose: shares the whole span evenly, and never checks that each number lies in its range.
    return (max(start) + d - min(start)) // (len(start) - 1)
