# Wrong on purpose: joins each stick onto the running stick, in the order given.
def connect_sticks(sticks):
    running = sticks[0]
    total = 0
    for stick in sticks[1:]:
        running += stick
        total += running
    return total
