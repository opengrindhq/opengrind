import heapq


class Entry:
    def __init__(self, priority, task_id):
        self.priority = priority
        self.task_id = task_id

    def __lt__(self, other):
        # The entry that should run first is the smaller one: higher priority, then higher task id.
        if self.priority != other.priority:
            return self.priority > other.priority
        return self.task_id > other.task_id


class TaskManager:
    def __init__(self, tasks):
        self.owner = {}  # task id -> user id
        self.current = {}  # task id -> current priority
        self.heap = []  # entries, the best in front; an entry is stale unless it matches current
        for user_id, task_id, priority in tasks:
            self.add(user_id, task_id, priority)

    def add(self, user_id, task_id, priority):
        self.owner[task_id] = user_id
        self.current[task_id] = priority
        heapq.heappush(self.heap, Entry(priority, task_id))

    def edit(self, task_id, new_priority):
        self.current[task_id] = new_priority
        heapq.heappush(self.heap, Entry(new_priority, task_id))

    def rmv(self, task_id):
        del self.owner[task_id]
        del self.current[task_id]

    def exec_top(self):
        while self.heap:
            top = self.heap[0]
            now = self.current.get(top.task_id)  # None once the task has run or been removed
            heapq.heappop(self.heap)
            if now == top.priority:
                del self.current[top.task_id]
                return self.owner.pop(top.task_id)
        return -1
