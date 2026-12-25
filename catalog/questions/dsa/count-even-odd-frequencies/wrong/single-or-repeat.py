def count_even_odd_frequencies(arr: list[int]) -> list[int]:
    # Wrong on purpose: only a tally of one counts as odd; any repeat is treated as even.
    tallies = {}
    for value in arr:
        tally = tallies.get(value, 0) + 1
        tallies[value] = tally
    odd = 0
    for tally in tallies.values():
        if tally == 1:
            odd += 1
    return [odd, len(tallies) - odd]
