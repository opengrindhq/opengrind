def number_of_beams(bank: list[str]) -> int:
    counts = [row.count("1") for row in bank]
    total = 0
    for i, count in enumerate(counts):
        if count == 0:
            continue
        # Only the nearest busy row below can be reached; any busier row beyond it is blocked.
        for j in range(i + 1, len(counts)):
            if counts[j]:
                total += count * counts[j]
                break
    return total
