def max_vacation_days(flights: list[list[int]], days: list[list[int]]) -> int:
    n, k = len(days), len(days[0])

    def best_from(city: int, week: int) -> int:
        """The most vacation days from this week to the end, standing in `city` on its Monday."""
        if week == k:
            return 0
        totals = []
        for there in range(n):
            if there == city or flights[city][there] == 1:
                gain = days[there][week]
                rest = best_from(there, week + 1)
                totals.append(gain + rest)
        best = max(totals)
        return best

    return best_from(0, 0)
