def find_isolated(intervals: list[list[int]]) -> list[list[int]]:
    result = []
    for i, (start, end) in enumerate(intervals):
        clear = True
        for j, (other_start, other_end) in enumerate(intervals):
            if i != j and start <= other_end and other_start <= end:
                clear = False
                break
        if clear:
            result.append([start, end])
    return sorted(result)
