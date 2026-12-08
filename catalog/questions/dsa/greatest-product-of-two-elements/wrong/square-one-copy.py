def greatest_product_pair(arr: list[int]) -> int:
    # Wrong on purpose: a square like 7 times 7 is accepted even when 7 appears only once.
    values = set(arr)
    best = -1
    for x in values:
        a = 1
        while a * a <= x:
            if x % a == 0 and x // a in values and a in values:
                best = max(best, x)
            a += 1
    return best
