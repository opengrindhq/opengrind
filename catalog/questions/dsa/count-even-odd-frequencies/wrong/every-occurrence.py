def count_even_odd_frequencies(arr: list[int]) -> list[int]:
    # Wrong on purpose: adds up the tallies instead of counting different values.
    tallies = {}
    for value in arr:
        tally = tallies.get(value, 0) + 1
        tallies[value] = tally
    odd = sum(tally for tally in tallies.values() if tally % 2 == 1)
    even = sum(tally for tally in tallies.values() if tally % 2 == 0)
    return [odd, even]
