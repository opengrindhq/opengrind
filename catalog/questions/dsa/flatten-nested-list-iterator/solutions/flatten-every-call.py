class NestedIterator:
    def __init__(self, nested_list):
        self.nested_list = nested_list
        self.pos = 0

    def _flatten(self):
        out = []

        def walk(items):
            for item in items:
                if item.is_integer():
                    out.append(item.get_integer())
                else:
                    walk(item.get_list())

        walk(self.nested_list)
        return out

    def has_next(self):
        return self.pos < len(self._flatten())

    def next(self):
        value = self._flatten()[self.pos]
        self.pos += 1
        return value
