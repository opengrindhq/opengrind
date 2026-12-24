import random


class Solution:
    def __init__(self, head):
        self.head = head

    def get_random(self):
        answer = None
        seen = 0
        node = self.head
        while node:
            seen += 1
            # The newest node takes the answer with chance one over the number of nodes seen so far.
            draw = random.randint(1, seen)
            if draw == 1:
                answer = node
            node = node.next
        return answer.val
