import random


class Solution:
    def __init__(self, head):
        self.values = []
        node = head
        while node:
            self.values.append(node.val)
            node = node.next

    def get_random(self):
        # Wrong on purpose: the first node is never picked, and a one-node list has no range left.
        return self.values[random.randrange(1, len(self.values))]
