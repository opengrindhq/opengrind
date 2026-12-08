def find_peaks(mountain: list[int]) -> list[int]:
    # Wrong on purpose: a position tied with a neighbour counts as a peak.
    peaks = []
    for i in range(1, len(mountain) - 1):
        if mountain[i] >= mountain[i - 1] and mountain[i] >= mountain[i + 1]:
            peaks.append(i)
    return peaks
