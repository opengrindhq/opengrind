def paint_new_area(intervals: list[list[int]]) -> list[int]:
    coords = sorted({x for span in intervals for x in span})
    index = {v: i for i, v in enumerate(coords)}
    parent = list(range(len(coords)))

    def find(cell: int) -> int:
        while parent[cell] != cell:
            parent[cell] = parent[parent[cell]]
            cell = parent[cell]
        return cell

    result = []
    for day, (start, end) in enumerate(intervals):
        first, last = index[start], index[end]
        total = 0
        k = find(first)
        while k < last:
            gained = coords[k + 1] - coords[k]
            total += gained
            after = k + 1
            parent[k] = after
            k = find(after)
        result.append(total)
    return result
