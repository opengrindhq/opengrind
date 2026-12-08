def top_k_stream(nums: list[int], k: int) -> list[list[int]]:
    out = []
    for end in range(1, len(nums) + 1):
        counts = {}
        for x in nums[:end]:
            counts[x] = counts.get(x, 0) + 1
        ranked = sorted(counts, key=lambda v: (-counts[v], v))
        out.append(ranked[:k])
    return out
