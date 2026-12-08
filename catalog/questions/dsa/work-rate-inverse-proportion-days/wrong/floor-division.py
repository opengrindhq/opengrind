def days_needed(workers_before: int, days_before: int, workers_after: int) -> float:
    # Wrong on purpose: integer division drops the fraction of a day.
    return workers_before * days_before // workers_after
