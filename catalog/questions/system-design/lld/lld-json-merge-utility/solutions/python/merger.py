from pathtext import PathText


class Merger:
    """Builds the merged copy of two objects, asking the rules how to combine each pair of values."""

    def __init__(self, rules):
        self.rules = rules

    def merge(self, base, update):
        return self.merge_objects('', base, update)

    def merge_objects(self, path, base, update):
        result = base.copy()
        for key, theirs in update.fields.items():
            child = PathText.join(path, key)
            mine = result.fields.get(key)
            if mine is None:
                result.fields[key] = theirs.copy()
            else:
                result.fields[key] = self.rules.rule_for(child).combine(mine, theirs, self, child)
        return result
