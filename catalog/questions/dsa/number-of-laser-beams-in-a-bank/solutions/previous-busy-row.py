def number_of_beams(bank: list[str]) -> int:
    total = 0
    previous = 0
    for row in bank:
        count = row.count("1")
        if count == 0:
            continue
        beams = previous * count
        total += beams
        previous = count
    return total
