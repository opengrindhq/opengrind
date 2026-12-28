class TreeLocks:
    def __init__(self, parent: list[int]):
        self.parent = parent
        self.children = [[] for _ in parent]
        for node in range(1, len(parent)):
            self.children[parent[node]].append(node)
        self.owner = [0] * len(parent)  # 0 means unlocked; users are 1 and up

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
        ancestor = self.parent[num]
        while ancestor != -1:
            if self.owner[ancestor]:
                return False
            ancestor = self.parent[ancestor]
        # Walk the whole subtree below num, collecting the locked nodes.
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
