import sys


def min_camera_cover(root) -> int:
    # Wrong on purpose: the root is never given a camera when it is left unwatched.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 2_000))
    cameras = 0

    def state(node) -> int:
        nonlocal cameras
        if node is None:
            return 2
        left, right = state(node.left), state(node.right)
        if left == 0 or right == 0:
            cameras += 1
            return 1
        if left == 1 or right == 1:
            return 2
        return 0

    state(root)
    return cameras
