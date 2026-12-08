def shortest_missing_sequence(rolls: list[int], k: int) -> int:
    # Cut the rolls into the fewest pieces that each show every face. Any sequence up to
    # the number of full pieces can be taken, and one longer cannot.
    seen = set()
    pieces = 0
    for r in rolls:
        seen.add(r)
        if len(seen) == k:
            pieces += 1
            seen.clear()
    return pieces + 1
