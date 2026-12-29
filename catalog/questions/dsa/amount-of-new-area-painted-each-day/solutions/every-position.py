def paint_new_area(intervals: list[list[int]]) -> list[int]:
    painted = set()
    result = []
    for day, (start, end) in enumerate(intervals):
        fresh = [x for x in range(start, end) if x not in painted]
        painted.update(fresh)
        result.append(len(fresh))
    return result
