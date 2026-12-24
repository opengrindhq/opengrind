def meeting_scheduler(slots1: list[list[int]], slots2: list[list[int]], duration: int) -> list[int]:
    best = []
    for first in slots1:
        for second in slots2:
            start = max(first[0], second[0])  # the later start
            end = min(first[1], second[1])  # the earlier end
            length = end - start
            if length >= duration and (not best or start < best[0]):
                best = [start, start + duration]
    return best
