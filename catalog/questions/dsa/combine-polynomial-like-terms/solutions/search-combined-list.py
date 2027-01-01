def combine_like_terms(coefficients: list[int], degrees: list[int]) -> list[list[int]]:
    combined = []
    for coefficient, degree in zip(coefficients, degrees):
        place = 0
        while place < len(combined) and combined[place][1] != degree:
            place += 1
        if place == len(combined):
            combined.append([0, degree])
        combined[place][0] += coefficient
    ordered = sorted(combined, key=lambda entry: entry[1], reverse=True)
    return [entry for entry in ordered if entry[0] != 0]
