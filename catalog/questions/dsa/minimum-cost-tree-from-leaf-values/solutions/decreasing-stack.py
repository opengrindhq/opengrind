def mct_from_leaf_values(arr: list[int]) -> int:
    # The leaves still waiting to be used up, largest at the bottom. The bottom entry is larger than any leaf.
    stack = [float("inf")]
    total = 0
    for leaf in arr:
        while stack[-1] <= leaf:
            # small is no larger than the leaf on either side of it, so it is used up now.
            small = stack.pop()
            partner = min(stack[-1], leaf)
            cost = small * partner
            total += cost
        stack.append(leaf)
    # What is left falls from bottom to top, so the top one's only neighbour is the one under it.
    while len(stack) > 2:
        small = stack.pop()
        partner = stack[-1]
        cost = small * partner
        total += cost
    return total
