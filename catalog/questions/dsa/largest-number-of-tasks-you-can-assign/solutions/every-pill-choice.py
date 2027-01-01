from itertools import combinations


def max_task_assign(tasks: list[int], workers: list[int], pills: int, strength: int) -> int:
    tasks = sorted(tasks)
    workers = sorted(workers)
    m = len(workers)

    def count_done(line: list[int]) -> int:
        # No pills left to place: from the weakest worker up, each takes the easiest task left if they can.
        next_task = 0
        for w in line:
            if next_task < len(tasks) and tasks[next_task] <= w:
                next_task += 1
        return next_task

    best = 0
    for chosen in combinations(range(m), pills):
        # These workers, by position, get the pills.
        boosted = workers[:]
        for i in chosen:
            boosted[i] += strength
        done = count_done(sorted(boosted))
        best = max(best, done)
    return best
