class NestedIterator:
    def __init__(self, nested_list):
        self.out = []
        def go(xs):
            for x in xs:
                if x.is_integer():
                    self.out.append(x.get_integer())
                else:
                    go(x.get_list())
        go(nested_list)
        self.out.reverse()

    def next(self):
        return self.out.pop()

    def has_next(self):
        return bool(self.out)
