from collections import deque


def predict_party_victory(senate):
    n = len(senate)
    radiant = deque(i for i, c in enumerate(senate) if c == "R")
    dire = deque(i for i, c in enumerate(senate) if c == "D")
    while radiant and dire:
        r, d = radiant.popleft(), dire.popleft()
        # The earlier senator acts first, bans the other, and votes again next round.
        if r < d:
            radiant.append(r + n)
        else:
            dire.append(d + n)
    return "Radiant" if radiant else "Dire"
