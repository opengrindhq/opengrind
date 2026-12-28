def smallest_base_segment(segment_size: int, missing_data: str) -> str:
    counts = {}
    for ch in missing_data:
        counts[ch] = counts.get(ch, 0) + 1
    letters = sorted(counts)
    if len(letters) > segment_size:
        return "-1"

    copies = 0
    total = segment_size + 1
    while total > segment_size:
        copies += 1
        # What one copy must hold: each count split over the copies, rounded up.
        share = {letter: (counts[letter] + copies - 1) // copies for letter in letters}
        must = "".join(letter * share[letter] for letter in letters)
        total = len(must)

    return "a" * (segment_size - total) + must
