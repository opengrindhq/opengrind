def top_k_stream(nums: list[int], k: int) -> list[list[int]]:
    counts = {}
    top = []
    out = []
    for x in nums:
        count = counts.get(x, 0) + 1
        counts[x] = count
        # Only x changed. Lift it out: the numbers left are still in the right order.
        if x in top:
            top.remove(x)
        pos = 0
        while pos < len(top):
            other = top[pos]
            other_count = counts[other]
            if other_count > count or (other_count == count and other < x):
                pos += 1  # other still ranks ahead of x
            else:
                break
        top.insert(pos, x)
        del top[k:]
        out.append(list(top))
    return out
