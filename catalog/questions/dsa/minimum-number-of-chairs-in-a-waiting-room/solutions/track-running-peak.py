def minimum_chairs(s):
    occupied = 0
    most = 0
    for event in s:
        if event == "E":
            occupied += 1
            most = max(most, occupied)
        else:
            occupied -= 1
    return most
