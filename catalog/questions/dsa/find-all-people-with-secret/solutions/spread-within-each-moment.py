from collections import defaultdict


def find_all_people(n: int, meetings: list[list[int]], first_person: int) -> list[int]:
    knows = [False] * n
    knows[0] = True
    knows[first_person] = True
    meetings = sorted(meetings, key=lambda meeting: meeting[2])
    start = 0
    while start < len(meetings):
        moment = meetings[start][2]
        end = start
        while end < len(meetings) and meetings[end][2] == moment:
            end += 1
        # The meetings at one moment form a graph. The secret spreads from everyone who already knows it.
        graph = defaultdict(list)
        for x, y, _ in meetings[start:end]:
            graph[x].append(y)
            graph[y].append(x)
        stack = [person for person in graph if knows[person]]
        while stack:
            person = stack.pop()
            for other in graph[person]:
                if not knows[other]:
                    knows[other] = True
                    stack.append(other)
        start = end
    return [person for person in range(n) if knows[person]]
