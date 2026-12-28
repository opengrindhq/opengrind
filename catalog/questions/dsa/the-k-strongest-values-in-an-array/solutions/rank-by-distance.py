def get_strongest(arr: list[int], k: int) -> list[int]:
    ordered = sorted(arr)
    middle = (len(ordered) - 1) // 2
    centre = ordered[middle]
    measured = []
    for value in ordered:
        distance = abs(value - centre)
        measured.append((distance, value))
    # Farthest first, and on a tie the bigger value first.
    ranked = sorted(measured, reverse=True)
    picked = [pair[1] for pair in ranked[:k]]
    return picked
