def common_free_time(people: list[list[int]]) -> bool:
    k = len(people)
    starts = [flat[i] for flat in people for i in range(0, len(flat), 2)]
    for moment in starts:
        free = 0
        for flat in people:
            for i in range(0, len(flat), 2):
                if flat[i] <= moment <= flat[i + 1]:
                    # One stretch is enough: a person counts once.
                    free += 1
                    break
        if free == k:
            return True
    return False
