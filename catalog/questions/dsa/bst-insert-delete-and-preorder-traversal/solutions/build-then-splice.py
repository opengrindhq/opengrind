from dataclasses import dataclass


@dataclass(eq=False)
class Node:
    val: int
    left: "Node | None" = None
    right: "Node | None" = None


def insert(top, value):
    leaf = Node(value)
    if top is None:
        return leaf
    node = top
    while True:
        if value < node.val:
            if node.left is None:
                node.left = leaf
                return top
            node = node.left
        else:
            if node.right is None:
                node.right = leaf
                return top
            node = node.right


def remove(root, target):
    parent, cur = None, root
    while cur.val != target:
        parent, cur = cur, (cur.left if target < cur.val else cur.right)

    if cur.left is None or cur.right is None:
        replacement = cur.left if cur.left is not None else cur.right
    else:
        above, smallest = cur, cur.right
        while smallest.left is not None:
            above, smallest = smallest, smallest.left
        if above is cur:
            smallest.left = cur.left  # It keeps its own right side.
        else:
            above.left = smallest.right
            smallest.left, smallest.right = cur.left, cur.right
        replacement = smallest

    if parent is None:
        return replacement
    if parent.left is cur:
        parent.left = replacement
    else:
        parent.right = replacement
    return root


def preorder(root):
    out = []
    stack = [root] if root is not None else []
    while stack:
        node = stack.pop()
        out.append(node.val)
        if node.right is not None:
            stack.append(node.right)
        if node.left is not None:
            stack.append(node.left)
    return out


def preorder_after_delete(values: list[int], target: int) -> list[int]:
    tree = None
    for value in values:
        tree = insert(tree, value)
    tree = remove(tree, target)
    return preorder(tree)
