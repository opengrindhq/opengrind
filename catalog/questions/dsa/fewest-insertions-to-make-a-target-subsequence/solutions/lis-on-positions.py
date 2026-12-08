from bisect import bisect_left


def fewest_insertions(target, arr):
    position = {value: i for i, value in enumerate(target)}
    # tails[k]: the smallest place in target that ends an in-order run of length k + 1
    tails = []
    for value in arr:
        if value not in position:
            continue
        p = position[value]
        k = bisect_left(tails, p)
        if k == len(tails):
            tails.append(p)
        else:
            tails[k] = p
    return len(target) - len(tails)
