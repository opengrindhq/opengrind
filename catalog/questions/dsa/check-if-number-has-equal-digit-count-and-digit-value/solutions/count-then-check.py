def digit_count(num: str) -> bool:
    counts = [0] * 10
    for ch in num:
        counts[int(ch)] += 1
    return all(counts[i] == int(ch) for i, ch in enumerate(num))
