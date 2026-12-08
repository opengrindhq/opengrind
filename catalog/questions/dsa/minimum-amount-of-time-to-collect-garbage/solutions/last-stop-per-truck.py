def garbage_collection(garbage: list[str], travel: list[int]) -> int:
    total = sum(len(house) for house in garbage)
    # The last house that holds each kind of garbage, or -1 if no house does.
    last = {"M": -1, "P": -1, "G": -1}
    for i, house in enumerate(garbage):
        for kind in house:
            last[kind] = i
    # drive[i] is the number of minutes from house 0 to house i.
    drive = [0] * len(garbage)
    for i, t in enumerate(travel):
        drive[i + 1] = drive[i] + t
    for stop in last.values():
        if stop >= 0:
            total += drive[stop]
    return total
