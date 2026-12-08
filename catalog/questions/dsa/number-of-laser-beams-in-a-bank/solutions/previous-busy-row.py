def number_of_beams(bank: list[str]) -> int:
    total = 0
    previous = 0
    for row in bank:
        count = row.count("1")
        if count == 0:
            continue
        total += previous * count
        previous = count
    return total
