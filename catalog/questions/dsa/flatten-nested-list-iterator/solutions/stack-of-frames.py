class NestedIterator:
    def __init__(self, nested_list):
        # Each frame is [items, at]: a list we are inside, and how many of its items are passed.
        self.frames = [[nested_list, 0]]

    def has_next(self):
        while self.frames:
            top = self.frames[-1]
            items, at = top
            if at == len(items):
                self.frames.pop()
                continue
            item = items[at]
            if item.is_integer():
                return True
            top[1] = at + 1  # pass the sublist before stepping into it
            self.frames.append([item.get_list(), 0])
        return False

    def next(self):
        self.has_next()
        top = self.frames[-1]
        items, at = top
        top[1] = at + 1
        return items[at].get_integer()
