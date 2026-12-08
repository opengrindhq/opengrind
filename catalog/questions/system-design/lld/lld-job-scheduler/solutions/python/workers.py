class WorkerPool:
    """A fixed number of workers, W-1 upwards. The lowest free one is taken first."""

    def __init__(self, size):
        self.busy = [False] * max(0, size)

    def has_free(self):
        return not all(self.busy)

    def take(self):
        for index, taken in enumerate(self.busy):
            if not taken:
                self.busy[index] = True
                return index + 1
        return 0

    def release(self, worker):
        self.busy[worker - 1] = False
