class Node:
    def __init__(self, depth):
        self.children = {}
        self.depth = depth  # how many letters are on the path to this node
        self.cost = float("inf")  # the cheapest word ending here, or infinity if none does
        self.fail = None  # the node for the longest proper suffix of this node's letters
        self.out = None  # the first node where a word ends: this one, or the nearest along the links


def minimum_cost(target, words, costs):
    INF = float("inf")
    root = Node(0)
    for word, price in zip(words, costs):
        node = root
        for letter in word:
            if letter not in node.children:
                node.children[letter] = Node(node.depth + 1)
            node = node.children[letter]
        node.cost = min(node.cost, price)

    # Breadth first, so a node's link is ready before its children need it. The list grows while we walk it.
    queue = [root]
    for node in queue:
        for letter, child in node.children.items():
            link = node.fail
            while link is not None and letter not in link.children:
                link = link.fail
            child.fail = root if link is None else link.children[letter]
            child.out = child if child.cost < INF else child.fail.out
            queue.append(child)

    n = len(target)
    best = [INF] * (n + 1)  # best[i] is the cheapest cost of building the first i letters
    best[0] = 0
    state = root
    for end in range(1, n + 1):
        ch = target[end - 1]
        while state is not root and ch not in state.children:
            state = state.fail
        state = state.children.get(ch, root)
        match = state.out
        # Every word ending here is on this chain, and no two have the same length.
        while match is not None:
            start = end - match.depth
            total = best[start] + match.cost
            if total < best[end]:
                best[end] = total
            match = match.fail.out
    return best[n] if best[n] != INF else -1
