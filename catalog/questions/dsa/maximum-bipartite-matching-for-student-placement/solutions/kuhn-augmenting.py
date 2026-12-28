def max_placements(mat: list[list[int]]) -> int:
    n = len(mat[0])
    job_holder = [-1] * n

    def try_student(student: int, visited: list[bool]) -> bool:
        for job in range(n):
            if mat[student][job] == 1 and not visited[job]:
                visited[job] = True
                holder = job_holder[job]
                if holder == -1 or try_student(holder, visited):
                    job_holder[job] = student
                    return True
        return False

    def take_turn(newcomer: int, visited: list[bool]) -> bool:
        got_job = try_student(newcomer, visited)
        return got_job

    placed = 0
    for newcomer in range(len(mat)):
        visited = [False] * n
        if take_turn(newcomer, visited):
            placed += 1
    return placed
