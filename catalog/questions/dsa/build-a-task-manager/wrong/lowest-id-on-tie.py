import heapq


class TaskManager:
    # Wrong on purpose: the heap orders ties by the lowest task id, so the lowest id runs first.
    def __init__(self, tasks):
        self.owner = {}
        self.current = {}
        self.heap = []
        for user_id, task_id, priority in tasks:
            self.add(user_id, task_id, priority)

    def add(self, user_id, task_id, priority):
        self.owner[task_id] = user_id
        self.current[task_id] = priority
        heapq.heappush(self.heap, (-priority, task_id))

    def edit(self, task_id, new_priority):
        self.current[task_id] = new_priority
        heapq.heappush(self.heap, (-new_priority, task_id))

    def rmv(self, task_id):
        del self.owner[task_id]
        del self.current[task_id]

    def exec_top(self):
        while self.heap:
            neg_priority, task_id = heapq.heappop(self.heap)
            if self.current.get(task_id) == -neg_priority:
                del self.current[task_id]
                return self.owner.pop(task_id)
        return -1
