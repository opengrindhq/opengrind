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
        best = best_priority = -1
        for task_id, priority in self.current.items():
            # A higher priority wins; on a tie, the higher task id wins.
            better = priority > best_priority or (priority == best_priority and task_id > best)
            if better:
                best = task_id
                best_priority = priority
        if best == -1:
            return -1
        user = self.owner[best]
        del self.owner[best]
        del self.current[best]
        return user
