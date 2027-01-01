def find_peaks(mountain: list[int]) -> list[int]:
    # First pass: keep the positions taller than the one before.
    rises = []
    for i in range(1, len(mountain) - 1):
        before, value = mountain[i - 1], mountain[i]
        if value > before:
            rises.append(i)
    # Second pass: of those, keep the ones taller than the one after.
    peaks = []
    for kept in rises:
        height, after = mountain[kept], mountain[kept + 1]
        if height > after:
            peaks.append(kept)
    return peaks
