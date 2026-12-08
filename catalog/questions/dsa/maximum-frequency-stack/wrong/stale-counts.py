from collections import defaultdict


class FreqStack:
    # Wrong on purpose: a popped value keeps its old count.
    def __init__(self):
        self.count = defaultdict(int)
        self.groups = defaultdict(list)
        self.max_count = 0

    def push(self, val):
        self.count[val] += 1
        f = self.count[val]
        self.groups[f].append(val)
        self.max_count = max(self.max_count, f)

    def pop(self):
        val = self.groups[self.max_count].pop()
        if not self.groups[self.max_count]:
            self.max_count -= 1
        return val
