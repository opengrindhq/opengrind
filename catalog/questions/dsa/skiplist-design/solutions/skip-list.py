import random

MAX_LEVEL = 16


class Node:
    def __init__(self, val, level):
        self.val = val
        self.next = [None] * level  # next[i] is the following node on list i


class Skiplist:
    def __init__(self):
        self.head = Node(-1, MAX_LEVEL)  # smaller than every value, so every walk starts from it

    def _random_level(self):
        level = 1
        while level < MAX_LEVEL and random.random() < 0.5:
            level += 1
        return level

    def _predecessors(self, num):
        # For each list, the last node whose value is below num.
        update = [None] * MAX_LEVEL
        node = self.head
        for lvl in range(MAX_LEVEL - 1, -1, -1):
            while node.next[lvl] is not None and node.next[lvl].val < num:
                node = node.next[lvl]
            update[lvl] = node
        return update

    def search(self, target):
        at = self.head
        for lvl in range(MAX_LEVEL - 1, -1, -1):
            while at.next[lvl] is not None and at.next[lvl].val < target:
                at = at.next[lvl]
        found = at.next[0]  # the first value that is not below target
        return found is not None and found.val == target

    def add(self, num):
        update = self._predecessors(num)
        node = Node(num, self._random_level())
        for lvl in range(len(node.next)):
            node.next[lvl] = update[lvl].next[lvl]
            update[lvl].next[lvl] = node

    def erase(self, num):
        update = self._predecessors(num)
        target = update[0].next[0]
        if target is None or target.val != num:
            return False
        for lvl in range(MAX_LEVEL):
            if update[lvl].next[lvl] is target:
                update[lvl].next[lvl] = target.next[lvl]
        return True
