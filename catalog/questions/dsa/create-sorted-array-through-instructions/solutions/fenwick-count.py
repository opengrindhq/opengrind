def create_sorted_array(instructions: list[int]) -> int:
    size = max(instructions)
    tree = [0] * (size + 1)
    cost = 0
    for seen, value in enumerate(instructions):
        less = 0
        i = value - 1
        while i > 0:
            less += tree[i]
            i -= i & -i
        at_most = 0
        i = value
        while i > 0:
            at_most += tree[i]
            i -= i & -i
        greater = seen - at_most
        cost += min(less, greater)
        i = value
        while i <= size:
            tree[i] += 1
            i += i & -i
    return cost % 1_000_000_007
