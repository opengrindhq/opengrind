class NestedIterator:
    def __init__(self, nested_list):
        self.root = nested_list
        self.pos = 0  # how many integers have been returned

    def _flatten(self):
        values = []

        def walk(items):
            for item in items:
                if item.is_integer():
                    values.append(item.get_integer())
                else:
                    walk(item.get_list())

        walk(self.root)
        return values

    def has_next(self):
        return self.pos < len(self._flatten())

    def next(self):
        value = self._flatten()[self.pos]
        self.pos += 1
        return value
