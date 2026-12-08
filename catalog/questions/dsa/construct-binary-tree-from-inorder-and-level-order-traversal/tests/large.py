# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def random_tree(rng):
    n = 500
    vals = rng.sample(list(range(-10000, 10001)), n)
    left = [-1] * n
    right = [-1] * n
    # Attach each node to a random earlier node that still has a free side.
    for i in range(1, n):
        p = rng.int(0, i - 1)
        while left[p] != -1 and right[p] != -1:
            p = rng.int(0, i - 1)
        if left[p] == -1 and (right[p] != -1 or rng.int(0, 1) == 0):
            left[p] = i
        else:
            right[p] = i
    # Level order: breadth-first from the root.
    order = [0]
    for x in order:
        if left[x] != -1:
            order.append(left[x])
        if right[x] != -1:
            order.append(right[x])
    level = [vals[x] for x in order]
    # Inorder: iterative, so the depth is not limited by recursion.
    inorder = []
    stack = []
    cur = 0
    while cur != -1 or stack:
        while cur != -1:
            stack.append(cur)
            cur = left[cur]
        cur = stack.pop()
        inorder.append(vals[cur])
        cur = right[cur]
    return {"inorder": inorder, "level_order": level}


def left_chain(rng):
    n = 500
    vals = rng.sample(list(range(-10000, 10001)), n)
    # Each node has only a left child: one long leaning line.
    # Level order is the list itself; inorder lists the deepest value first.
    return {"inorder": list(reversed(vals)), "level_order": vals}


def complete_tree(rng):
    n = 500
    vals = rng.sample(list(range(-10000, 10001)), n)
    # Heap layout: node i has children 2i+1 and 2i+2, so level order is the list itself.
    inorder = []
    stack = []
    cur = 0
    while cur < n or stack:
        while cur < n:
            stack.append(cur)
            cur = 2 * cur + 1
        cur = stack.pop()
        inorder.append(vals[cur])
        cur = 2 * cur + 2
    return {"inorder": inorder, "level_order": vals}
