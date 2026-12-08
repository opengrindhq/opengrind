from collections import defaultdict


def valid_arrangement(pairs: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: the splicing walk always begins at the first pair's start.
    leaving = defaultdict(list)
    for start, end in pairs:
        leaving[start].append(end)
    stack = [pairs[0][0]]
    route = []
    while stack:
        v = stack[-1]
        if leaving[v]:
            stack.append(leaving[v].pop())
        else:
            route.append(stack.pop())
    route.reverse()
    return [[route[i], route[i + 1]] for i in range(len(route) - 1)]
