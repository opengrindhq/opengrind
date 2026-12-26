def have_conflict(event1: list[str], event2: list[str]) -> bool:
    def hour(time: str) -> int:
        return int(time[:2])

    start1, end1 = hour(event1[0]), hour(event1[1])
    start2, end2 = hour(event2[0]), hour(event2[1])
    not_before = start1 <= end2
    not_after = start2 <= end1
    return not_before and not_after
