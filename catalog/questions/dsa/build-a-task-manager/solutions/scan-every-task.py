class TaskManager:
    def __init__(self, tasks):
        self.owner = {}  # task id -> user id
        self.current = {}  # task id -> current priority
        for user_id, task_id, priority in tasks:
            self.add(user_id, task_id, priority)

    def add(self, user_id, task_id, priority):
        self.owner[task_id] = user_id
        self.current[task_id] = priority

    def edit(self, task_id, new_priority):
        self.current[task_id] = new_priority

    def rmv(self, task_id):
        del self.owner[task_id]
        del self.current[task_id]

    def exec_top(self):
        if not self.current:
            return -1
        best = max(self.current, key=lambda t: (self.current[t], t))
        del self.current[best]
        return self.owner.pop(best)
