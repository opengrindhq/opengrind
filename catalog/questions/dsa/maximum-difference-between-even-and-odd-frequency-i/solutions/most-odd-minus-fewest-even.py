def max_difference(s: str) -> int:
    counts = {}
    for letter in s:
        count = counts.get(letter, 0) + 1
        counts[letter] = count
    most_odd = 0  # 0 means none kept yet: a letter in s has a count of at least 1
    fewest_even = 0
    for count in counts.values():
        if count % 2 == 1:
            if count > most_odd:
                most_odd = count
        elif fewest_even == 0 or count < fewest_even:
            fewest_even = count
    return most_odd - fewest_even
