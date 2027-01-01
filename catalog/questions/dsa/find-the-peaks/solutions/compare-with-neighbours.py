def find_peaks(mountain: list[int]) -> list[int]:
    peaks = []
    for i in range(1, len(mountain) - 1):  # the two ends have one neighbour, so they never count
        before, value, after = mountain[i - 1], mountain[i], mountain[i + 1]
        if value > before and value > after:
            peaks.append(i)
    return peaks
