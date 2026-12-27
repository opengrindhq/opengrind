from dataclasses import dataclass


@dataclass(eq=False)
class Node:
    letter: str
    left: "Node | None" = None
    right: "Node | None" = None


def ternary_tree(expression: str) -> list[str]:
    pending = []  # Finished subtrees that still wait for their condition, the newest last.
    n = len(expression)
    for i in range(n - 1, -1, -1):
        c = expression[i]
        if c == "?" or c == ":":
            continue
        node = Node(c)
        if i + 1 < n and expression[i + 1] == "?":
            node.left = pending.pop()  # The true branch was finished last.
            node.right = pending.pop()
        pending.append(node)

    out = []
    queue = [pending[-1]]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        if node is None:
            out.append("#")
            continue
        out.append(node.letter)
        queue.append(node.left)
        queue.append(node.right)
    while out and out[-1] == "#":
        out.pop()
    return out
