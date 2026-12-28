def count_turns(root: TreeNode, source: int, destination: int) -> int:
    def find_parent(child):
        # Search from the root, level by level, for the node whose child is `child`.
        nodes = [root]
        for node in nodes:
            if node.left is not None:
                if node.left.val == child:
                    return node.val, 'L'
                nodes.append(node.left)
            if node.right is not None:
                if node.right.val == child:
                    return node.val, 'R'
                nodes.append(node.right)
        raise ValueError("value not in tree")

    def climb_to_root(value):
        labels = []
        while value != root.val:
            value, label = find_parent(value)
            labels.append(label)
        return labels

    source_labels = climb_to_root(source)
    dest_labels = climb_to_root(destination)

    # Both climbs end with the same labels once they are on the same nodes. Count those.
    shared = 0
    while shared < min(len(source_labels), len(dest_labels)) and source_labels[-1 - shared] == dest_labels[-1 - shared]:
        shared += 1

    # The path climbs from source, then goes down to destination, without the shared part.
    going_up = source_labels[:len(source_labels) - shared]
    going_down = dest_labels[:len(dest_labels) - shared][::-1]
    path = going_up + going_down
    turns = 0
    for i in range(1, len(path)):
        if path[i] != path[i - 1]:
            turns += 1
    return turns
