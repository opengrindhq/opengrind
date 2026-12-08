def have_conflict(event1: list[str], event2: list[str]) -> bool:
    def minutes(time: str) -> int:
        return int(time[:2]) * 60 + int(time[3:])

    start1, end1 = minutes(event1[0]), minutes(event1[1])
    start2, end2 = minutes(event2[0]), minutes(event2[1])
    # Both checks are needed: each event must start no later than the other one ends.
    return start1 <= end2 and start2 <= end1
