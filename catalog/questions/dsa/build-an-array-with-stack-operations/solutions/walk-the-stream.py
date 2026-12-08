def build_array(target: list[int], n: int) -> list[str]:
    # n is not needed: reading stops at the last target value.
    ops = []
    want = 0
    for x in range(1, target[-1] + 1):
        ops.append("Push")
        if x == target[want]:
            want += 1
        else:
            ops.append("Pop")
    return ops
