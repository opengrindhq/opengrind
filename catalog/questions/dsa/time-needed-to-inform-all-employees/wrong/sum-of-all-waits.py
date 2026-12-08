def num_of_minutes(n: int, head_id: int, manager: list[int], inform_time: list[int]) -> int:
    # Mistake: adds every employee's wait, as if the branches took turns instead of running side by side.
    return sum(inform_time)
