def min_max_distance(positions: list[int], k: int) -> float:
    gaps = [b - a for a, b in zip(positions, positions[1:])]
    parts = [1] * len(gaps)  # how many equal pieces each gap is cut into
    pieces = [float(gap) for gap in gaps]  # how long those pieces are
    longest = max(pieces)
    for station in range(1, k + 1):
        # Only a station in the gap with the longest pieces can bring the largest distance down.
        widest = pieces.index(longest)
        parts[widest] += 1
        pieces[widest] = gaps[widest] / parts[widest]
        longest = max(pieces)
    return longest
