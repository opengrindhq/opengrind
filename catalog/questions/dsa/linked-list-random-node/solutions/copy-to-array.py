import random


class Solution:
    def __init__(self, head):
        self.values = []
        node = head
        while node:
            self.values.append(node.val)
            node = node.next

    def get_random(self):
        index = random.randrange(len(self.values))
        return self.values[index]
