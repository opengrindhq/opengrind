def max_difference(s: str) -> int:
    counts = {}
    for letter in s:
        count = counts.get(letter, 0) + 1
        counts[letter] = count
    odds = []
    evens = []
    for count in counts.values():
        if count % 2 == 1:
            odds.append(count)
        else:
            evens.append(count)
    differences = []
    for odd in odds:
        for even in evens:
            difference = odd - even
            differences.append(difference)
    return max(differences)
