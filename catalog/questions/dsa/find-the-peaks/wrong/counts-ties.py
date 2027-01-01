def find_peaks(mountain: list[int]) -> list[int]:
    # Wrong on purpose: a position tied with a neighbour counts as a peak.
    peaks = []
    for i in range(1, len(mountain) - 1):
        before, value, after = mountain[i - 1], mountain[i], mountain[i + 1]
        if value >= before and value >= after:
            peaks.append(i)
    return peaks
