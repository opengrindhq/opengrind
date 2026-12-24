def min_difficulty(job_difficulty: list[int], d: int) -> int:
    n = len(job_difficulty)
    if n < d:
        return -1
    INF = float("inf")

    def cheapest(start: int, days: int) -> float:
        # Lowest total for the jobs from start to the end, using exactly `days` days.
        if start == n or days == 0:
            return 0 if start == n and days == 0 else INF
        best = INF
        hardest = 0
        for end in range(start, n):
            # Today does jobs start to end. Later days do the rest.
            hardest = max(hardest, job_difficulty[end])
            best = min(best, hardest + cheapest(end + 1, days - 1))
        result = best
        return result

    return int(cheapest(0, d))
