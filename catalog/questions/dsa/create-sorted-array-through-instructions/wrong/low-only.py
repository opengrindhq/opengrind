def create_sorted_array(instructions: list[int]) -> int:
    # Wrong on purpose: always pays the count of smaller numbers, never the smaller of the two counts.
    size = max(instructions)
    tree = [0] * (size + 1)
    cost = 0
    for value in instructions:
        less = 0
        i = value - 1
        while i > 0:
            less += tree[i]
            i -= i & -i
        cost += less
        i = value
        while i <= size:
            tree[i] += 1
            i += i & -i
    return cost % 1_000_000_007
