def number_of_beams(bank: list[str]) -> int:
    # One entry per device, holding its row. Devices come out sorted by row.
    counts = [row.count("1") for row in bank]
    devices = [r for r, c in enumerate(counts) for _ in range(c)]
    total = 0
    for a in range(len(devices)):
        for b in range(a + 1, len(devices)):
            r1, r2 = devices[a], devices[b]
            if r1 != r2 and not any(counts[r] for r in range(r1 + 1, r2)):
                total += 1
    return total
