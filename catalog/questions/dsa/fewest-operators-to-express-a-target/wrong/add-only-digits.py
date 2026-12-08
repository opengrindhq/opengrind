def least_ops_express_target(x, target):
    # Wrong on purpose: writes the target in base x and only ever adds copies of each power.
    pos = k = 0
    while target:
        target, cur = divmod(target, x)
        if k:
            pos = cur * k + pos
        else:
            pos = cur * 2
        k += 1
    return pos - 1
