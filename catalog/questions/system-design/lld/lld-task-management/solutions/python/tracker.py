from models import Change, Project, Task
from workflow import Workflow


class Tracker:
    """Owns the projects and tasks, gives out ids, and asks the workflow whether a move is allowed."""

    def __init__(self):
        self.projects = {}
        self.tasks = {}
        self.workflow = Workflow()

    def add_project(self, name):
        if not name:
            return ""
        project_id = f"P-{len(self.projects) + 1}"
        self.projects[project_id] = Project(project_id, name)
        return project_id

    def add_task(self, project, title, owner, due):
        found = self.projects.get(project)
        if found is None or not title or not owner or due < 0:
            return ""
        task_id = f"T-{len(self.tasks) + 1}"
        task = Task(task_id, title, owner, due, Workflow.START)
        self.tasks[task_id] = task
        found.tasks.append(task)
        return task_id

    def status(self, task):
        found = self.tasks.get(task)
        return "" if found is None else found.status

    def owner_of(self, task):
        found = self.tasks.get(task)
        return "" if found is None else found.owner

    def tasks_of(self, project):
        found = self.projects.get(project)
        return [] if found is None else [t.id for t in found.tasks]

    def move(self, task, status, by):
        found = self.tasks.get(task)
        if found is None or not by or not self.workflow.can_move(found.status, status):
            return False
        found.moves.append(Change(found.status, status, by))
        found.status = status
        return True

    def log(self, task):
        found = self.tasks.get(task)
        return [] if found is None else [c.line() for c in found.moves]

    def overdue(self, project, today):
        found = self.projects.get(project)
        if found is None:
            return []
        late = [t for t in found.tasks if t.status != "done" and t.due < today]
        late.sort(key=lambda t: t.due)
        return [t.id for t in late]

    def count_by_status(self, project, status):
        found = self.projects.get(project)
        return 0 if found is None else sum(1 for t in found.tasks if t.status == status)

    def tasks_of_owner(self, owner):
        return [t.id for t in self.tasks.values() if t.owner == owner]

    def add_transition(self, from_status, to_status):
        return self.workflow.allow(from_status, to_status)
