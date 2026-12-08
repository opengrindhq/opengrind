def greatest_product_pair(arr: list[int]) -> int:
    count = {}
    for v in arr:
        count[v] = count.get(v, 0) + 1
    for x in sorted(count, reverse=True):
        a = 1
        while a * a <= x:
            if x % a == 0:
                b = x // a
                if a == b:
                    if count.get(a, 0) >= 2:
                        return x
                elif a in count and b in count:
                    return x
            a += 1
    return -1
