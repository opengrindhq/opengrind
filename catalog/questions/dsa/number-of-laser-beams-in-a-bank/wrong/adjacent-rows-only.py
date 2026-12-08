def number_of_beams(bank: list[str]) -> int:
    # Wrong on purpose: joins only neighbouring rows, so an empty row between two busy rows cuts the beam.
    counts = [row.count("1") for row in bank]
    return sum(counts[i] * counts[i + 1] for i in range(len(counts) - 1))
