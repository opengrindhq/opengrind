def count_copies(original: list[int], bounds: list[list[int]]) -> int:
    count = 0
    for first in range(bounds[0][0], bounds[0][1] + 1):
        moved = first - original[0]
        fits = True
        for i in range(len(original)):
            value = original[i] + moved
            if not bounds[i][0] <= value <= bounds[i][1]:
                fits = False
                break
        if fits:
            count += 1
    return count
