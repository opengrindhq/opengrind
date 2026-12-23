def create_sorted_array(instructions: list[int]) -> int:
    size = max(instructions)
    tally = [0] * (size + 1)  # tally[v]: how many times v is in the container
    cost = 0
    for value in instructions:
        less = 0
        for v in range(1, value):
            less += tally[v]
        greater = 0
        for v in range(value + 1, size + 1):
            greater += tally[v]
        cost += min(less, greater)
        tally[value] += 1
    return cost % 1_000_000_007
