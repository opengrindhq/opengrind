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
        steps = random.randrange(count)
        node = self.head
        for _ in range(steps):
            node = node.next
        return node.val
