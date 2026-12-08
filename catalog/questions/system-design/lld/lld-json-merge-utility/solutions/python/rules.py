from models import Arr, Obj
from pathtext import PathText


class Overwrite:
    """The update wins, except that two objects are merged key by key."""

    def combine(self, base, update, merger, path):
        if isinstance(base, Obj) and isinstance(update, Obj):
            return merger.merge_objects(path, base, update)
        return update.copy()


class Keep:
    """The base value stays, whole."""

    def combine(self, base, update, merger, path):
        return base


class Append:
    """Joins two lists, base first, and leaves anything else to another rule."""

    def __init__(self, otherwise):
        self.otherwise = otherwise

    def combine(self, base, update, merger, path):
        if isinstance(base, Arr) and isinstance(update, Arr):
            joined = base.copy()
            joined.items.extend(item.copy() for item in update.items)
            return joined
        return self.otherwise.combine(base, update, merger, path)


class Rules:
    """Which merge rule applies at each exact path, and the default for the rest."""

    def __init__(self):
        overwrite = Overwrite()
        self.modes = {'overwrite': overwrite, 'append': Append(overwrite), 'keep': Keep()}
        self.by_path = {}
        self.fallback = overwrite

    def set(self, path, mode):
        rule = self.modes.get(mode)
        if rule is None:
            return False
        if not path:
            self.fallback = rule
            return True
        if PathText.split(path) is None:
            return False
        self.by_path[path] = rule
        return True

    def rule_for(self, path):
        return self.by_path.get(path, self.fallback)
