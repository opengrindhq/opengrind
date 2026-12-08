def count_fair_indexes(a: list[int], b: list[int]) -> int:
    count = 0
    for k in range(len(a) - 1):
        if sum(a[:k + 1]) == sum(a[k + 1:]) == sum(b[:k + 1]) == sum(b[k + 1:]):
            count += 1
    return count
