def max_task_assign(tasks: list[int], workers: list[int], pills: int, strength: int) -> int:
    # Wrong on purpose: a pill always goes to the worker who meets the easiest task left.
    tasks = sorted(tasks)
    workers = sorted(workers)

    def can_finish(k: int) -> bool:
        easy = tasks[:k]
        strong = workers[len(workers) - k:]
        i = 0
        left = pills
        for w in strong:
            if i < k and easy[i] <= w:
                i += 1
            elif i < k and left > 0 and easy[i] <= w + strength:
                left -= 1
                i += 1
            else:
                return False
        return True

    lo, hi = 0, min(len(tasks), len(workers))
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if can_finish(mid):
            lo = mid
        else:
            hi = mid - 1
    return lo
