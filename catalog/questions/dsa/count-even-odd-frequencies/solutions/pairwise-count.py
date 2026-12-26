def count_even_odd_frequencies(arr: list[int]) -> list[int]:
    odd = 0
    even = 0
    seen = set()
    for value in arr:
        if value in seen:
            continue  # counted already: each value counts once
        seen.add(value)
        tally = 0
        for x in arr:
            if x == value:
                tally += 1
        if tally % 2 == 1:
            odd += 1
        else:
            even += 1
    return [odd, even]
