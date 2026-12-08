def sort_entries(entries: list[str]) -> list[str]:
    values = {'I': 1, 'V': 5, 'X': 10, 'L': 50, 'C': 100, 'D': 500, 'M': 1000}

    def score(entry: str) -> int:
        name, numeral = entry.split(' ')
        total = 0
        for i, letter in enumerate(numeral):
            value = values[letter]
            if i + 1 < len(numeral) and value < values[numeral[i + 1]]:
                total -= value
            else:
                total += value
        return len(name) + total

    return sorted(entries, key=score)
