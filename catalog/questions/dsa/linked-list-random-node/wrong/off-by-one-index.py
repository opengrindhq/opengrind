import random


class Solution:
    def __init__(self, head):
        self.values = []
        node = head
        while node:
            self.values.append(node.val)
            node = node.next

    def get_random(self):
        # Wrong on purpose: randint includes both ends, so the index can run one past the last value.
        return self.values[random.randint(0, len(self.values))]
