from collections import deque


def max_task_assign(tasks: list[int], workers: list[int], pills: int, strength: int) -> int:
    tasks = sorted(tasks)
    workers = sorted(workers)
    m = len(workers)

    def can_finish(k: int) -> bool:
        # The k easiest tasks against the k strongest workers, walked from the weakest of them up.
        window = deque()  # positions of untaken tasks within reach of a pill, easiest at the front
        next_task = 0
        left = pills
        for i in range(m - k, m):
            w = workers[i]
            reach = w + strength
            while next_task < k and tasks[next_task] <= reach:
                window.append(next_task)
                next_task += 1
            alone = len(window) > 0 and tasks[window[0]] <= w
            if alone:
                task = window.popleft()  # the easiest task, with no pill
            elif window and left > 0:
                left -= 1
                task = window.pop()  # the hardest task a pill can reach
            else:
                task = -1
            if task < 0:
                return False  # this worker has nothing to do, so k is too many
        return True

    lo, hi = 0, min(len(tasks), m)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if can_finish(mid):
            lo = mid  # mid works, so every smaller count does too
        else:
            hi = mid - 1  # mid is too many, so every bigger count is too
    return lo
