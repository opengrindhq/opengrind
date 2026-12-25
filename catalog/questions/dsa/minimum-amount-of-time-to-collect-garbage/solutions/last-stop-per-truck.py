def garbage_collection(garbage: list[str], travel: list[int]) -> int:
    bags = 0
    # The last house with each kind of garbage, or -1 if no house has it.
    last = {"M": -1, "P": -1, "G": -1}
    for i, house in enumerate(garbage):
        bags += len(house)
        for kind in house:
            last[kind] = i
    # drive[i] is the number of minutes from house 0 to house i.
    drive = [0] * len(garbage)
    for road, minutes in enumerate(travel):
        drive[road + 1] = drive[road] + minutes
    total = bags
    for kind, stop in last.items():
        if stop >= 0:
            total += drive[stop]
    return total
