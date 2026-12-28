from dataclasses import dataclass


@dataclass(eq=False)
class Node:
    val: int
    left: "Node | None" = None
    right: "Node | None" = None


def preorder_after_delete(values: list[int], target: int) -> list[int]:
    # Wrong on purpose: drop the target and rebuild the tree from what is left.
    rest = [v for v in values if v != target]
    root = None
    for v in rest:
        node = Node(v)
        if root is None:
            root = node
            continue
        cur = root
        while True:
            if v < cur.val:
                if cur.left is None:
                    cur.left = node
                    break
                cur = cur.left
            else:
                if cur.right is None:
                    cur.right = node
                    break
                cur = cur.right
    out = []
    stack = [root] if root is not None else []
    while stack:
        n = stack.pop()
        out.append(n.val)
        if n.right is not None:
            stack.append(n.right)
        if n.left is not None:
            stack.append(n.left)
    return out
