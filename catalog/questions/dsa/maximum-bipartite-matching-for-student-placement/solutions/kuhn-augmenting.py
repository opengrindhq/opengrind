def max_placements(mat: list[list[int]]) -> int:
    n = len(mat[0])
    job_holder = [-1] * n

    def try_student(student: int, visited: list[bool]) -> bool:
        for job in range(n):
            if mat[student][job] == 1 and not visited[job]:
                visited[job] = True
                if job_holder[job] == -1 or try_student(job_holder[job], visited):
                    job_holder[job] = student
                    return True
        return False

    placed = 0
    for student in range(len(mat)):
        if try_student(student, [False] * n):
            placed += 1
    return placed
