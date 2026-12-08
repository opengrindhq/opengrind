import heapq


class DueQueue:
    """The waiting jobs, earliest due time first, and the job scheduled first on a tie."""

    def __init__(self):
        self.heap = []

    def push(self, job):
        heapq.heappush(self.heap, (job.due, job.seq, job))

    def pop_due(self, now):
        if not self.heap or self.heap[0][0] > now:
            return None
        return heapq.heappop(self.heap)[2]

    def remove(self, job):
        self.heap = [entry for entry in self.heap if entry[2] is not job]
        heapq.heapify(self.heap)
