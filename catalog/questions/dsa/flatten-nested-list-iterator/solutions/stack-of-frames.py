class NestedIterator:
    def __init__(self, nested_list):
        # Each frame is [list being read, position in it]. The top frame is where the walk is.
        self.stack = [[nested_list, 0]]

    def has_next(self):
        while self.stack:
            items, i = self.stack[-1]
            if i == len(items):
                self.stack.pop()
                continue
            if items[i].is_integer():
                return True
            self.stack[-1][1] = i + 1
            self.stack.append([items[i].get_list(), 0])
        return False

    def next(self):
        self.has_next()
        items, i = self.stack[-1]
        self.stack[-1][1] = i + 1
        return items[i].get_integer()
