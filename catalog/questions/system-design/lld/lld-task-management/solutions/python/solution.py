from tracker import Tracker


class TaskManager:
    """The class the tests call. It only passes calls along to the tracker."""

    def __init__(self):
        self.tracker = Tracker()

    def add_project(self, name):
        return self.tracker.add_project(name)

    def add_task(self, project, title, owner, due):
        return self.tracker.add_task(project, title, owner, due)

    def status(self, task):
        return self.tracker.status(task)

    def owner_of(self, task):
        return self.tracker.owner_of(task)

    def tasks_of(self, project):
        return self.tracker.tasks_of(project)

    def move(self, task, status, by):
        return self.tracker.move(task, status, by)

    def log(self, task):
        return self.tracker.log(task)

    def overdue(self, project, today):
        return self.tracker.overdue(project, today)

    def count_by_status(self, project, status):
        return self.tracker.count_by_status(project, status)

    def tasks_of_owner(self, owner):
        return self.tracker.tasks_of_owner(owner)

    def add_transition(self, from_status, to_status):
        return self.tracker.add_transition(from_status, to_status)
