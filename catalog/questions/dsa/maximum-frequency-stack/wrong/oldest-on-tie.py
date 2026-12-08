from collections import defaultdict, deque


class FreqStack:
    # Wrong on purpose: each group is a queue, so among ties the oldest value comes out first.
    def __init__(self):
        self.count = defaultdict(int)
        self.groups = defaultdict(deque)
        self.max_count = 0

    def push(self, val):
        self.count[val] += 1
        f = self.count[val]
        self.groups[f].append(val)
        self.max_count = max(self.max_count, f)

    def pop(self):
        val = self.groups[self.max_count].popleft()
        self.count[val] -= 1
        if not self.groups[self.max_count]:
            self.max_count -= 1
        return val
