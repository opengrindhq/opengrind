def build_array(target: list[int], n: int) -> list[str]:
    # Wrong on purpose: reads the whole stream to n instead of stopping at the last target value.
    ops = []
    want = 0
    for x in range(1, n + 1):
        ops.append("Push")
        if want < len(target) and x == target[want]:
            want += 1
        else:
            ops.append("Pop")
    return ops
