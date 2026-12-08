def top_k_stream(nums: list[int], k: int) -> list[list[int]]:
    counts = {}
    top = []
    out = []
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
        if x in top:
            top.remove(x)
        pos = 0
        while pos < len(top) and (-counts[top[pos]], top[pos]) < (-counts[x], x):
            pos += 1
        top.insert(pos, x)
        del top[k:]
        out.append(list(top))
    return out
