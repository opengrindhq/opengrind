def first_duplicate_within(ids: list[int], times: list[int]) -> str:
    for j in range(len(ids)):
        for i in range(j):
            gap = times[j] - times[i]
            repeat = ids[i] == ids[j] and gap <= 10
            if repeat:
                return str(ids[j])
    return 'NONE'
