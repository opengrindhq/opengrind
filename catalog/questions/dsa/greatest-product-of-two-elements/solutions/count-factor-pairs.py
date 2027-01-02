def greatest_product_pair(arr: list[int]) -> int:
    count = {}
    for v in arr:
        count[v] = count.get(v, 0) + 1
    for x in sorted(count, reverse=True):
        for a in range(1, x + 1):
            if a * a > x:  # from here on b is smaller than a, so the pair was already tried
                break
            b, rest = x // a, x % a
            if rest != 0:
                continue
            if a == b:
                if count.get(a, 0) >= 2:  # equal factors need two copies
                    return x
            elif a in count and b in count:
                return x
    return -1
