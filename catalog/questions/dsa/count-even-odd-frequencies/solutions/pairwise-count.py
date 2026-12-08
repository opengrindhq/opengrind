def count_even_odd_frequencies(arr: list[int]) -> list[int]:
    odd = 0
    even = 0
    seen = set()
    for v in arr:
        if v in seen:
            continue
        seen.add(v)
        c = 0
        for x in arr:
            if x == v:
                c += 1
        if c % 2 == 1:
            odd += 1
        else:
            even += 1
    return [odd, even]
