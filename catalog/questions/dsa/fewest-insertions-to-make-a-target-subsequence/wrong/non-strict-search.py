from bisect import bisect_right


def fewest_insertions(target, arr):
    # Wrong on purpose: an equal place joins the run, so one value of target can be used twice.
    position = {value: i for i, value in enumerate(target)}
    tails = []
    for value in arr:
        if value not in position:
            continue
        p = position[value]
        k = bisect_right(tails, p)
        if k == len(tails):
            tails.append(p)
        else:
            tails[k] = p
    return len(target) - len(tails)
