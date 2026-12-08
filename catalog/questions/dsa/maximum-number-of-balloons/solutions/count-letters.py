def max_number_of_balloons(text: str) -> int:
    counts = {}
    for ch in text:
        counts[ch] = counts.get(ch, 0) + 1
    # One copy needs one b, a and n, and two l and two o. The letter that runs out first sets the limit.
    return min(
        counts.get("b", 0),
        counts.get("a", 0),
        counts.get("n", 0),
        counts.get("l", 0) // 2,
        counts.get("o", 0) // 2,
    )
