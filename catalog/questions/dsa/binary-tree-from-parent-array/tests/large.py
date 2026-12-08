N = 100000


def random_tree(rng):
    # Each new node joins a random earlier node that still has room for a child.
    labels = list(range(N))
    rng.shuffle(labels)
    count = [0] * N
    parent = [0] * N
    parent[labels[0]] = -1
    open_nodes = [labels[0]]
    for k in range(1, N):
        j = rng.int(0, len(open_nodes) - 1)
        p = open_nodes[j]
        c = labels[k]
        parent[c] = p
        count[p] += 1
        if count[p] == 2:
            open_nodes[j] = open_nodes[-1]
            open_nodes.pop()
        open_nodes.append(c)
    return {'parent': parent}


def chain_row(rng):
    # One chain: each node is the only child of the next, so the tree is 100,000 levels deep.
    return {'parent': [i + 1 for i in range(N - 1)] + [-1]}


def heap_row(rng):
    # Heap-shaped: the children of node i are 2i+1 and 2i+2, so the tree is as balanced as it can be.
    return {'parent': [-1] + [(i - 1) // 2 for i in range(1, N)]}
