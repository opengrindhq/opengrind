def rearrange_alternating(arr: list[int]) -> list[int]:
    nonneg, neg = [], []
    for x in arr:
        if x >= 0:
            nonneg.append(x)
        else:
            neg.append(x)
    out = []
    i = 0
    while i < len(nonneg) and i < len(neg):
        out.append(nonneg[i])
        out.append(neg[i])
        i += 1
    out.extend(nonneg[i:])
    out.extend(neg[i:])
    return out
