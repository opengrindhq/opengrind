def minimum_time_required(jobs: list[int], k: int) -> int:
    # Wrong on purpose: each job goes to the worker with the smallest total so far.
    loads = [0] * k
    for job in jobs:
        w = loads.index(min(loads))
        load = loads[w]
        loads[w] = load + job
    return max(loads)
