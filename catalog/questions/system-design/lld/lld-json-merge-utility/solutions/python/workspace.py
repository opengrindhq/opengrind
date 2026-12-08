from models import Arr, Obj, Scalar
from pathtext import PathText


class Workspace:
    """The named documents, and the only place that changes them."""

    def __init__(self):
        self.docs = {}

    def create(self, name):
        if not name or name in self.docs:
            return False
        self.docs[name] = Obj()
        return True

    def put(self, doc, path, literal):
        root = self.docs.get(doc)
        keys = PathText.split(path)
        value = Scalar.parse(literal)
        if root is None or keys is None or value is None:
            return False
        parent = root.walk(keys[:-1])
        if parent is None:
            return False
        parent.fields[keys[-1]] = value
        return True

    def push(self, doc, path, literal):
        root = self.docs.get(doc)
        keys = PathText.split(path)
        value = Scalar.parse(literal)
        if root is None or keys is None or value is None:
            return False
        parent = root.walk(keys[:-1])
        if parent is None:
            return False
        existing = parent.fields.get(keys[-1])
        if existing is None:
            existing = Arr()
            parent.fields[keys[-1]] = existing
        elif not isinstance(existing, Arr):
            return False
        existing.items.append(value)
        return True

    def show(self, doc):
        root = self.docs.get(doc)
        return '' if root is None else root.render()

    def merge(self, base, update, target, merger):
        first = self.docs.get(base)
        second = self.docs.get(update)
        if first is None or second is None or not target:
            return False
        self.docs[target] = merger.merge(first, second)
        return True
