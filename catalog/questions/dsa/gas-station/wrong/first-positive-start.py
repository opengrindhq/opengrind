def can_complete_circuit(gas: list[int], cost: list[int]) -> int:
    # Wrong on purpose: starts at the first stop whose own fuel covers its own leg, without driving the lap.
    for i in range(len(gas)):
        if gas[i] >= cost[i]:
            return i
    return -1
