class Node:
    def __init__(self):
        self.children = {}
        self.cost = float("inf")  # the cheapest word ending here, or infinity if none does


def minimum_cost(target, words, costs):
    INF = float("inf")
    root = Node()
    for word, price in zip(words, costs):
        node = root
        for letter in word:
            if letter not in node.children:
                node.children[letter] = Node()
            node = node.children[letter]
        node.cost = min(node.cost, price)

    n = len(target)
    best = [INF] * (n + 1)  # best[i] is the cheapest cost of building the first i letters
    best[0] = 0
    for start in range(n):
        if best[start] == INF:
            continue
        node = root
        for end in range(start + 1, n + 1):
            node = node.children.get(target[end - 1])
            if node is None:
                break
            total = best[start] + node.cost
            if total < best[end]:
                best[end] = total
    return best[n] if best[n] != INF else -1
