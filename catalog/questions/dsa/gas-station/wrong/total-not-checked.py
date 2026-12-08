def can_complete_circuit(gas: list[int], cost: list[int]) -> int:
    # Wrong on purpose: the one-pass reset, but the whole circle's fuel is never compared with its cost.
    start = 0
    tank = 0
    for i in range(len(gas)):
        tank += gas[i] - cost[i]
        if tank < 0:
            start = i + 1
            tank = 0
    return start if start < len(gas) else -1
