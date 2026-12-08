class TaskQueue:
    """The shared line of waiting tasks, kept in the order they were submitted."""

    def __init__(self):
        self.waiting = []

    def add(self, task):
        self.waiting.append(task)

    def take(self, policy):
        """Removes and returns the task the policy picks, or None if nothing waits."""
        if not self.waiting:
            return None
        task = policy.pick(self.waiting)
        self.waiting.remove(task)
        return task

    def drain(self):
        everything = list(self.waiting)
        self.waiting.clear()
        return everything

    def size(self):
        return len(self.waiting)
