from collections import deque


def predict_party_victory(senate):
    radiant = deque(i for i, c in enumerate(senate) if c == "R")
    dire = deque(i for i, c in enumerate(senate) if c == "D")
    while radiant and dire:
        r, d = radiant.popleft(), dire.popleft()
        if r < d:
            radiant.append(r)
        else:
            dire.append(d)
    return "Radiant" if radiant else "Dire"
