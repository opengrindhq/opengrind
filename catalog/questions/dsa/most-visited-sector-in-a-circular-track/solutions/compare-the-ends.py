def most_visited(n: int, rounds: list[int]) -> list[int]:
    start, end = rounds[0], rounds[-1]
    result = []
    for sector in range(1, n + 1):
        if start <= end:
            busiest = start <= sector <= end
        else:
            # The last lap passes sector n and continues from sector 1.
            busiest = sector >= start or sector <= end
        if busiest:
            result.append(sector)
    return result
