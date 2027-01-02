def max_prefix_mex_sum(arr: list[int]) -> int:
    firsts = []
    spares = []
    for value in sorted(arr):
        if firsts and firsts[-1] == value:
            spares.append(value)
        else:
            firsts.append(value)
    order = firsts + spares

    total = 0
    mex = 0
    for placed in range(1, len(order) + 1):
        value = order[placed - 1]
        # Only the value the MEX is waiting for can raise it.
        if value == mex:
            mex += 1
        total += mex
    return total
