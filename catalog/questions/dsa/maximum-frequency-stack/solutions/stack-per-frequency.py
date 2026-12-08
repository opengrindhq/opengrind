from collections import defaultdict


class FreqStack:
    def __init__(self):
        self.count = defaultdict(int)  # how many times each value is in the stack now
        self.groups = defaultdict(list)  # groups[f]: the values whose count reached f, newest last
        self.max_count = 0

    def push(self, val: int) -> None:
        self.count[val] += 1
        f = self.count[val]
        self.groups[f].append(val)
        self.max_count = max(self.max_count, f)

    def pop(self) -> int:
        val = self.groups[self.max_count].pop()
        self.count[val] -= 1
        if not self.groups[self.max_count]:
            self.max_count -= 1
        return val
