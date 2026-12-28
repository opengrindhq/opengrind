class TreeLocks:
    # Wrong on purpose: an upgrade never looks at the ancestors, so a locked ancestor does not stop it.
    def __init__(self, parent: list[int]):
        self.parent = parent
        self.children = [[] for _ in parent]
        for node in range(1, len(parent)):
            self.children[parent[node]].append(node)
        self.owner = [0] * len(parent)

    def lock(self, num: int, user: int) -> bool:
        if self.owner[num]:
            return False
        self.owner[num] = user
        return True

    def unlock(self, num: int, user: int) -> bool:
        if self.owner[num] != user:
            return False
        self.owner[num] = 0
        return True

    def upgrade(self, num: int, user: int) -> bool:
        if self.owner[num]:
            return False
        locked_below = []
        waiting = list(self.children[num])
        while waiting:
            node = waiting.pop()
            if self.owner[node]:
                locked_below.append(node)
            waiting.extend(self.children[node])
        if not locked_below:
            return False
        for node in locked_below:
            self.owner[node] = 0
        self.owner[num] = user
        return True
