def min_lifts(notes: list[int], k: int) -> int:
    # Wrong on purpose: compares each note only with the one before it, ignoring the run's total span.
    lifts = 0
    for i in range(1, len(notes)):
        if abs(notes[i] - notes[i - 1]) > k:
            lifts += 1
    return lifts
