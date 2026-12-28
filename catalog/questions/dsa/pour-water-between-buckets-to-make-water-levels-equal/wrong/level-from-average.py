def max_equal_level(buckets: list[int], loss: int) -> float:
    # Wrong on purpose: pour everything down to the average, then spread that one leak evenly.
    n = len(buckets)
    average = sum(buckets) / n
    spare = arrives = short = 0
    for i, water in enumerate(buckets):
        over = max(0, water - average)
        under = max(0, average - water)
        spare += over
        short += under
        arrives = spare * (100 - loss) / 100
    leaked = spare - arrives
    return average - leaked / n
