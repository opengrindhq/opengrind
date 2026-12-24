import sys


def min_camera_cover(root) -> int:
    # Wrong on purpose: a leaf counts as already watched, so it never asks for a camera of its own.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 2_000))
    cameras = 0

    def state(node) -> int:
        nonlocal cameras
        if node is None:
            return 2
        left, right = state(node.left), state(node.right)
        if node.left is None and node.right is None:
            here = 2
        elif left == 0 or right == 0:
            cameras += 1
            here = 1
        elif left == 1 or right == 1:
            here = 2
        else:
            here = 0
        return here

    top = state(root)
    total = cameras + 1 if top == 0 else cameras
    return total
