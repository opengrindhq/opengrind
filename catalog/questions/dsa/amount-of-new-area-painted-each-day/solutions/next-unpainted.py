def paint_new_area(intervals: list[list[int]]) -> list[int]:
    coords = sorted({x for span in intervals for x in span})
    index = {v: i for i, v in enumerate(coords)}
    parent = list(range(len(coords)))

    def find(k: int) -> int:
        while parent[k] != k:
            parent[k] = parent[parent[k]]
            k = parent[k]
        return k

    result = []
    for start, end in intervals:
        total = 0
        last = index[end]
        k = find(index[start])
        while k < last:
            total += coords[k + 1] - coords[k]
            parent[k] = k + 1
            k = find(k + 1)
        result.append(total)
    return result
