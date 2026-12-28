class Succession:
    def __init__(self, king_name: str):
        self.king = king_name
        self.children: dict[str, list[str]] = {}  # each parent's children, in birth order
        self.dead: set[str] = set()

    def birth(self, parent_name: str, child_name: str) -> None:
        self.children.setdefault(parent_name, []).append(child_name)

    def death(self, name: str) -> None:
        self.dead.add(name)

    def get_inheritance_order(self) -> list[str]:
        order = []
        stack = [self.king]
        while stack:
            name = stack.pop()
            if name not in self.dead:
                order.append(name)
            kids = self.children.get(name, [])
            # Reversed, so the eldest child is on top of the stack and is walked first.
            stack.extend(reversed(kids))
        return order
