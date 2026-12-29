class Node:
    def __init__(self, val: int):
        self.val = val
        self.left = None
        self.right = None


def max_depth(arr: list[int]) -> int:
    root = Node(arr[0])
    best = 1
    for x in arr[1:]:
        below = root
        d = 1
        while below:
            cur = below
            d += 1
            if x < cur.val:
                below = cur.left
                if not below:
                    cur.left = Node(x)
            else:
                below = cur.right
                if not below:
                    cur.right = Node(x)
        best = max(best, d)
    return best
