def first_duplicate_within(ids: list[int], times: list[int]) -> str:
    for j in range(len(ids)):
        for i in range(j):
            if ids[i] == ids[j] and times[j] - times[i] <= 10:
                return str(ids[j])
    return 'NONE'
