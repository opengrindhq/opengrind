class NestedIterator:
    def __init__(self, nested_list):
        # Wrong on purpose: reads the top level and one level below it, and never goes deeper.
        self.values = []
        for item in nested_list:
            if item.is_integer():
                self.values.append(item.get_integer())
            else:
                for inner in item.get_list():
                    if inner.is_integer():
                        self.values.append(inner.get_integer())
        self.values.reverse()

    def has_next(self):
        return bool(self.values)

    def next(self):
        return self.values.pop()
