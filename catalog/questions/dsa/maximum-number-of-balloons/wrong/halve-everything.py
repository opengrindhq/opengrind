def max_number_of_balloons(text: str) -> int:
    # Wrong on purpose: halves the count of every letter, not only the doubled ones.
    counts = {}
    for ch in text:
        counts[ch] = counts.get(ch, 0) + 1
    return min(counts.get(ch, 0) // 2 for ch in "balon")
