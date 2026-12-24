def find_all_people(n: int, meetings: list[list[int]], first_person: int) -> list[int]:
    # Wrong on purpose: one pass in time order, so a meeting at a shared moment only helps if its partner
    # already knows when that particular meeting is reached.
    knows = [False] * n
    knows[0] = True
    knows[first_person] = True
    meetings = sorted(meetings, key=lambda meeting: meeting[2])
    for x, y, _ in meetings:
        if knows[x] or knows[y]:
            knows[x] = True
            knows[y] = True
    return [person for person in range(n) if knows[person]]
