def max_placements(mat: list[list[int]]) -> int:
    # Wrong on purpose: each student takes the first free liked job and is never moved.
    n = len(mat[0])
    taken = [False] * n
    count = 0
    for student in range(len(mat)):
        for job in range(n):
            if mat[student][job] == 1 and not taken[job]:
                taken[job] = True
                count += 1
                break
    return count
