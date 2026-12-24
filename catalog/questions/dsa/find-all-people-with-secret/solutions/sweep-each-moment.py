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
        # Keep sweeping this moment's meetings until one full sweep passes the secret on nowhere.
        changed = True
        while changed:
            changed = False
            for x, y, _ in meetings[start:end]:
                if knows[x] != knows[y]:
                    knows[x] = True
                    knows[y] = True
                    changed = True
        start = end
    return [person for person in range(n) if knows[person]]
