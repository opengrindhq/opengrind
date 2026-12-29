def min_unhappiness(happiness: list[int]) -> int:
    line = happiness[:]  # line[k] is the guest at slot k + 1
    total = sum(abs(guest - place) for place, guest in enumerate(line, start=1))
    for last in range(len(line) - 1, 0, -1):
        for left in range(last):
            ahead, behind = line[left], line[left + 1]
            if ahead > behind:
                slot, next_slot = left + 1, left + 2
                before = abs(ahead - slot) + abs(behind - next_slot)
                after = abs(behind - slot) + abs(ahead - next_slot)
                line[left], line[left + 1] = behind, ahead
                total += after - before
    return total
