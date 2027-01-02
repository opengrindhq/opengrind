def max_equal_length(a: list[int], b: list[int]) -> int:
    sum_a = sum(a)
    sum_b = sum(b)
    if sum_a != sum_b:
        return -1
    cuts_a = []
    total = 0
    for x in a:
        total += x
        cuts_a.append(total)
    cuts_b = []
    total = 0
    for y in b:
        total += y
        cuts_b.append(total)
    count = 0
    for cut in cuts_b:
        for i in range(len(cuts_a)):
            if cuts_a[i] == cut:
                count += 1
                break
    return count
