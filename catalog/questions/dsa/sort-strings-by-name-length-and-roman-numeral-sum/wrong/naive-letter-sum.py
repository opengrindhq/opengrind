def sort_entries(entries: list[str]) -> list[str]:
    # Wrong on purpose: adds every letter of the numeral, so IV counts as 6 instead of 4.
    values = {'I': 1, 'V': 5, 'X': 10, 'L': 50, 'C': 100, 'D': 500, 'M': 1000}

    def score(entry: str) -> int:
        name, numeral = entry.split(' ')
        return len(name) + sum(values[letter] for letter in numeral)

    return sorted(entries, key=score)
