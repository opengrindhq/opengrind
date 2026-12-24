import sys


def min_camera_cover(root) -> int:
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 2_000))
    cameras = 0

    # 0: not watched yet, so the parent must take a camera. 1: has a camera. 2: watched by a child's camera.
    def state(node) -> int:
        nonlocal cameras
        if node is None:
            return 2
        left, right = state(node.left), state(node.right)
        if left == 0 or right == 0:
            cameras += 1
            here = 1
        elif left == 1 or right == 1:
            here = 2
        else:
            here = 0
        return here

    top = state(root)
    # The root has no parent to take a camera for it.
    total = cameras + 1 if top == 0 else cameras
    return total
