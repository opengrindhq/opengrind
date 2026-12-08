def have_conflict(event1: list[str], event2: list[str]) -> bool:
    def hour(time: str) -> int:
        return int(time[:2])

    return hour(event1[0]) <= hour(event2[1]) and hour(event2[0]) <= hour(event1[1])
