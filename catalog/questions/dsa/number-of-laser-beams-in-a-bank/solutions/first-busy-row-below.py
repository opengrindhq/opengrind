def number_of_beams(bank: list[str]) -> int:
    counts = [row.count("1") for row in bank]
    total = 0
    for i, count in enumerate(counts):
        if count == 0:
            continue
        # The first busy row below blocks every beam that would go past it.
        for j in range(i + 1, len(counts)):
            if counts[j] > 0:
                beams = count * counts[j]
                total += beams
                break
    return total
