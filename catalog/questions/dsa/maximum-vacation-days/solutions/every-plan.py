def max_vacation_days(flights: list[list[int]], days: list[list[int]]) -> int:
    n, k = len(days), len(days[0])

    def best_from(city: int, week: int) -> int:
        if week == k:
            return 0
        options = [city] + [c for c in range(n) if c != city and flights[city][c] == 1]
        return max(days[c][week] + best_from(c, week + 1) for c in options)

    return best_from(0, 0)
