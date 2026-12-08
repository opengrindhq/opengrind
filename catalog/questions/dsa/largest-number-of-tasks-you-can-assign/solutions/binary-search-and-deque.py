from collections import deque


def max_task_assign(tasks: list[int], workers: list[int], pills: int, strength: int) -> int:
    tasks = sorted(tasks)
    workers = sorted(workers)

    def can_finish(k: int) -> bool:
        # The k easiest tasks against the k strongest workers, walked from the weakest of them up.
        easy = tasks[:k]
        strong = workers[len(workers) - k:]
        window = deque()  # tasks some worker can reach with a pill, easiest at the front
        next_task = 0
        left = pills
        for w in strong:
            while next_task < k and easy[next_task] <= w + strength:
                window.append(easy[next_task])
                next_task += 1
            if window and window[0] <= w:
                window.popleft()
            elif window and left > 0:
                window.pop()
                left -= 1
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
