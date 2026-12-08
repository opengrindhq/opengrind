from merger import Merger
from rules import Rules
from workspace import Workspace


class JsonMerger:
    """The class the tests call. It only passes calls along."""

    def __init__(self):
        self.workspace = Workspace()
        self.rules = Rules()
        self.merger = Merger(self.rules)

    def new_doc(self, doc):
        return self.workspace.create(doc)

    def put(self, doc, path, value):
        return self.workspace.put(doc, path, value)

    def push(self, doc, path, value):
        return self.workspace.push(doc, path, value)

    def show(self, doc):
        return self.workspace.show(doc)

    def merge(self, base, update, target):
        return self.workspace.merge(base, update, target, self.merger)

    def set_rule(self, path, mode):
        return self.rules.set(path, mode)
