class NestedIterator:
    def __init__(self, nested_list):
        self.values = []

        def walk(items):
            for item in items:
                if item.is_integer():
                    self.values.append(item.get_integer())
                else:
                    walk(item.get_list())

        walk(nested_list)
        self.values.reverse()

    def has_next(self):
        return bool(self.values)

    def next(self):
        return self.values.pop()
