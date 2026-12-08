def least_ops_express_target(x, target):
    # Digits of target in base x, lowest first. pos: cheapest cost when the running total ends at or above the
    # digits so far; neg: cheapest cost when it ends below. k is the power of x the current digit stands for.
    pos = neg = k = 0
    while target:
        target, cur = divmod(target, x)
        if k:
            pos, neg = min(cur * k + pos, (cur + 1) * k + neg), min((x - cur) * k + pos, (x - cur - 1) * k + neg)
        else:
            pos, neg = cur * 2, (x - cur) * 2
        k += 1
    return min(pos, k + neg) - 1
