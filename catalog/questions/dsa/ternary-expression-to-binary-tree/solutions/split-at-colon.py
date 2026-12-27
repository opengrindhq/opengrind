from dataclasses import dataclass


@dataclass(eq=False)
class Node:
    letter: str
    left: "Node | None" = None
    right: "Node | None" = None


def ternary_tree(expression: str) -> list[str]:
    # The colon that belongs to the first question mark of text.
    def matching_colon(text):
        unmatched = 0  # Question marks read so far whose colon has not come yet.
        for k in range(1, len(text)):
            if text[k] == "?":
                unmatched += 1
            elif text[k] == ":":
                unmatched -= 1
                if unmatched == 0:
                    return k
        return -1

    # Builds the subtree that text describes.
    def build(text):
        node = Node(text[0])
        if len(text) > 1:
            colon = matching_colon(text)
            node.left = build(text[2:colon])
            node.right = build(text[colon + 1:])
        return node

    out = []
    queue = [build(expression)]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        if node is None:
            out.append("#")
            continue
        out.append(node.letter)
        queue.append(node.left)
        queue.append(node.right)
    while out and out[-1] == "#":
        out.pop()
    return out
