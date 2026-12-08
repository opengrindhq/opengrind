def validate_binary_tree_nodes(n: int, left_child: list[int], right_child: list[int]) -> bool:
    for root in range(n):
        seen = set()
        stack = [root]
        clean = True
        while stack:
            node = stack.pop()
            if node in seen:
                clean = False
                break
            seen.add(node)
            for child in (left_child[node], right_child[node]):
                if child != -1:
                    stack.append(child)
        if clean and len(seen) == n:
            return True
    return False
