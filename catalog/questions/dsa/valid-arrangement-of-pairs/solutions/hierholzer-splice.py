from collections import defaultdict


def valid_arrangement(pairs: list[list[int]]) -> list[list[int]]:
    leaving = defaultdict(list)
    balance = defaultdict(int)
    for start, end in pairs:
        leaving[start].append(end)
        balance[start] += 1
        balance[end] -= 1
    first = next((v for v in balance if balance[v] == 1), pairs[0][0])

    stack = [first]
    route = []
    while stack:
        v = stack[-1]
        if leaving[v]:
            stack.append(leaving[v].pop())
        else:
            route.append(stack.pop())
    route.reverse()
    return [[route[i], route[i + 1]] for i in range(len(route) - 1)]
