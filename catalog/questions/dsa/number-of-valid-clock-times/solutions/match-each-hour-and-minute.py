def count_time(time: str) -> int:
    def choices(pattern: str, limit: int) -> int:
        total = 0
        for value in range(limit):
            digits = f"{value:02d}"
            if all(p == "?" or p == d for p, d in zip(pattern, digits)):
                total += 1
        return total

    return choices(time[:2], 24) * choices(time[3:], 60)
