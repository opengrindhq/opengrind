def number_of_beams(bank: list[str]) -> int:
    # Wrong on purpose: joins every two busy rows, ignoring any busy row that lies between them.
    counts = [row.count("1") for row in bank if "1" in row]
    total = 0
    for i in range(len(counts)):
        for j in range(i + 1, len(counts)):
            total += counts[i] * counts[j]
    return total
