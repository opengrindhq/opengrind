class Succession:
    def __init__(self, king_name: str):
        self.king = king_name
        self.children: dict[str, list[str]] = {}
        self.parent: dict[str, str] = {}
        self.dead: set[str] = set()

    def birth(self, parent_name: str, child_name: str) -> None:
        self.children.setdefault(parent_name, []).append(child_name)
        self.parent[child_name] = parent_name

    def death(self, name: str) -> None:
        # Wrong on purpose: the dead person is cut out of the tree, and with them their whole line.
        parent = self.parent.get(name)
        if parent is not None:
            self.children[parent].remove(name)
        self.dead.add(name)

    def get_inheritance_order(self) -> list[str]:
        order = []
        stack = [self.king]
        while stack:
            name = stack.pop()
            if name not in self.dead:
                order.append(name)
            stack.extend(reversed(self.children.get(name, [])))
        return order
