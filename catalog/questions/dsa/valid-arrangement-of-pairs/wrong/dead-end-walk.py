from collections import defaultdict


def valid_arrangement(pairs: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: walk from the right start, take the first unused pair each time, and stop when stuck.
    leaving = defaultdict(list)
    balance = defaultdict(int)
    for start, end in pairs:
        leaving[start].append(end)
        balance[start] += 1
        balance[end] -= 1
    node = next((v for v in balance if balance[v] == 1), pairs[0][0])
    arrangement = []
    while leaving[node]:
        nxt = leaving[node].pop(0)
        arrangement.append([node, nxt])
        node = nxt
    return arrangement
