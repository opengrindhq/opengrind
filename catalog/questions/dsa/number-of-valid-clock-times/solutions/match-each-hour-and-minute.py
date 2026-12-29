def count_time(time: str) -> int:
    hours = count_matches(time[:2], 24)
    minutes = count_matches(time[3:], 60)
    answer = hours * minutes
    return answer


def count_matches(pattern: str, limit: int) -> int:
    total = 0
    for value in range(limit):
        tens, ones = value // 10, value % 10
        if pattern[0] in ("?", str(tens)) and pattern[1] in ("?", str(ones)):
            total += 1
    return total
