class FifoPolicy:
    """The task that has waited longest goes first."""

    def pick(self, waiting):
        return waiting[0]


class PriorityPolicy:
    """The highest priority goes first, and the earliest submitted among equals."""

    def pick(self, waiting):
        best = waiting[0]
        for task in waiting:
            if task.priority > best.priority:
                best = task
        return best
