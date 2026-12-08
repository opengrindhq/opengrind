def max_number_of_balloons(text: str) -> int:
    # Wrong on purpose: needs only one l and one o per copy, forgetting that the word uses each twice.
    counts = {}
    for ch in text:
        counts[ch] = counts.get(ch, 0) + 1
    return min(counts.get(ch, 0) for ch in "balon")
