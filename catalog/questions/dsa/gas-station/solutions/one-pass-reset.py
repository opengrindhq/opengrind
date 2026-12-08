def can_complete_circuit(gas: list[int], cost: list[int]) -> int:
    total = 0
    tank = 0
    start = 0
    for i in range(len(gas)):
        step = gas[i] - cost[i]
        total += step
        tank += step
        if tank < 0:
            # No stop from the old start up to here can begin the lap, so the next stop is the new candidate.
            start = i + 1
            tank = 0
    return start if total >= 0 else -1
