def number_of_beams(bank: list[str]) -> int:
    counts = [row.count("1") for row in bank]
    # Every device as (row, column), from the top row down.
    devices = [(r, c) for r, row in enumerate(bank) for c, cell in enumerate(row) if cell == "1"]
    total = 0
    for a in range(len(devices)):
        r1 = devices[a][0]
        partners = []
        for b in range(a + 1, len(devices)):
            r2 = devices[b][0]
            if r1 != r2 and not any(counts[r] for r in range(r1 + 1, r2)):
                partners.append(devices[b])
        total += len(partners)
    return total
