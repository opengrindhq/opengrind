def meeting_scheduler(slots1: list[list[int]], slots2: list[list[int]], duration: int) -> list[int]:
    slots1 = sorted(slots1)
    slots2 = sorted(slots2)
    i = j = 0
    while i < len(slots1) and j < len(slots2):
        first, second = slots1[i], slots2[j]
        start = max(first[0], second[0])  # the later start
        end = min(first[1], second[1])  # the earlier end
        length = end - start
        if length >= duration:
            meeting = [start, start + duration]
            return meeting
        # The slot that ends first is over before any later slot of the other person starts.
        if first[1] < second[1]:
            i += 1
        else:
            j += 1
    return []
