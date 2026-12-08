import sys


def min_camera_cover(root) -> int:
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 2_000))
    cameras = 0

    # 0: not watched yet, so the parent must put a camera on it. 1: has a camera. 2: watched by a child's camera.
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

    if state(root) == 0:
        cameras += 1
    return cameras
