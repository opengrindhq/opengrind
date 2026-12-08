def max_matched(g: list[int], s: list[int]) -> int:
    total = 0
    # Each child meets only cookies of the same parity, so the two groups are independent.
    for parity in (0, 1):
        kids = sorted(x for x in g if x % 2 == parity)
        cookies = sorted(x for x in s if x % 2 == parity)
        i = 0
        for cookie in cookies:
            if i < len(kids) and cookie >= kids[i]:
                i += 1
        total += i
    return total
