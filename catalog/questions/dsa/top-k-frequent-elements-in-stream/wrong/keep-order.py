def top_k_stream(nums: list[int], k: int) -> list[list[int]]:
    # Wrong on purpose: a value already in the top list never moves when its count rises.
    counts = {}
    top = []
    out = []
    for x in nums:
        count = counts.get(x, 0) + 1
        counts[x] = count
        if x not in top:
            pos = 0
            while pos < len(top) and (-counts[top[pos]], top[pos]) < (-count, x):
                pos += 1
            top.insert(pos, x)
            del top[k:]
        out.append(list(top))
    return out
