def count_buses(stops: list[int]) -> list[int]:
    starts = []
    for stop in range(1, len(stops) + 1):
        here = stops[stop - 1]
        taken = 0  # buses here that started at a smaller stop
        for earlier in range(1, stop):
            if stop % earlier == 0:
                taken += starts[earlier - 1]
        starts.append(here - taken)
    return starts
