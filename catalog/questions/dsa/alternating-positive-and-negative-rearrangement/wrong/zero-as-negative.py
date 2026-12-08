def rearrange_alternating(arr: list[int]) -> list[int]:
    # Wrong on purpose: zero is filed with the negative values, though the task counts it as non-negative.
    nonneg = [x for x in arr if x > 0]
    neg = [x for x in arr if x <= 0]
    out = []
    i = 0
    while i < len(nonneg) and i < len(neg):
        out.append(nonneg[i])
        out.append(neg[i])
        i += 1
    out.extend(nonneg[i:])
    out.extend(neg[i:])
    return out
