"""Generators for the random and chain tests. Each takes the harness's seeded `rng` and returns the arguments
by name. Expected outputs are computed by the build, never written here."""


def _traversals(keys):
    # Insert the keys in order into a search tree, then return its inorder and postorder lists.
    left, right = {}, {}
    root = keys[0]
    for value in keys[1:]:
        node = root
        while True:
            side = left if value < node else right
            if node in side:
                node = side[node]
            else:
                side[node] = value
                break
    inorder = []
    stack = []
    node = root
    while stack or node is not None:
        while node is not None:
            stack.append(node)
            node = left.get(node)
        node = stack.pop()
        inorder.append(node)
        node = right.get(node)
    # Walking root, right, left and then reversing gives the postorder list.
    walk = []
    stack = [root]
    while stack:
        node = stack.pop()
        walk.append(node)
        if node in left:
            stack.append(left[node])
        if node in right:
            stack.append(right[node])
    return inorder, walk[::-1]


def random_small(rng):
    keys = rng.sample(range(-20, 21), rng.int(3, 12))
    inorder, postorder = _traversals(keys)
    return {"inorder": inorder, "postorder": postorder}


def random_medium(rng):
    keys = rng.sample(range(-3000, 3001), rng.int(200, 400))
    inorder, postorder = _traversals(keys)
    return {"inorder": inorder, "postorder": postorder}


def random_max(rng):
    keys = rng.sample(range(-3000, 3001), 3000)
    inorder, postorder = _traversals(keys)
    return {"inorder": inorder, "postorder": postorder}


def max_right_chain(rng):
    # Every node has only a right child: the smallest value is the root.
    keys = sorted(rng.sample(range(-3000, 3001), 3000))
    return {"inorder": keys, "postorder": keys[::-1]}


def max_left_chain(rng):
    # Every node has only a left child: the largest value is the root.
    keys = sorted(rng.sample(range(-3000, 3001), 3000))
    return {"inorder": keys, "postorder": keys}
