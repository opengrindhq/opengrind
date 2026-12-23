class Node:
    def __init__(self, val, next=None):
        self.val = val
        self.next = next


class Skiplist:
    def __init__(self):
        self.head = Node(-1)  # smaller than every value, so every walk starts from it

    def _last_below(self, num):
        # The last node whose value is below num.
        node = self.head
        while node.next is not None and node.next.val < num:
            node = node.next
        return node

    def search(self, target):
        at = self.head
        while at.next is not None and at.next.val < target:
            at = at.next
        found = at.next  # the first value that is not below target
        return found is not None and found.val == target

    def add(self, num):
        before = self._last_below(num)
        before.next = Node(num, before.next)

    def erase(self, num):
        before = self._last_below(num)
        target = before.next
        if target is None or target.val != num:
            return False
        before.next = target.next
        return True
