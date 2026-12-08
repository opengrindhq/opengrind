def have_conflict(event1: list[str], event2: list[str]) -> bool:
    def minutes(time: str) -> int:
        return int(time[:2]) * 60 + int(time[3:])

    start1 = minutes(event1[0])
    end2 = minutes(event2[1])
    return start1 <= end2
