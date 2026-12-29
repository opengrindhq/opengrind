def leaf_nodes(preorder: list[int]) -> list[int]:
    leaves = []
    waiting = []  # nodes with a free child place, newest last
    lefts = []  # the left entry of each waiting node, once it is read
    for entry in preorder:
        if waiting:
            parent = waiting[-1]
            if len(lefts) < len(waiting):
                lefts.append(entry)  # the newest node's left place was free
            else:
                left = lefts.pop()  # entry fills the right place, so parent is done
                waiting.pop()
                if left == -1 and entry == -1:
                    leaves.append(parent)
        if entry != -1:
            waiting.append(entry)  # a node waits for its own two children
    return leaves
