import random


class Solution:
    def __init__(self, head):
        self.head = head

    def get_random(self):
        count = 0
        node = self.head
        while node:
            count += 1
            node = node.next
        # Every position from 0 to count - 1 is equally likely.
        steps = random.randrange(count)
        node = self.head
        for step in range(1, steps + 1):
            node = node.next
        return node.val
