from collections import deque


def min_trips(boxes, ports_count, max_boxes, max_weight):
    n = len(boxes)
    weight_before = [0]  # weight_before[b]: the weight of every box before box b
    changes = [0]  # changes[b]: how many times the port changes from box 0 to box b
    for b in range(n):
        weight_before.append(weight_before[b] + boxes[b][1])
        if b > 0:
            changes.append(changes[b - 1] + (boxes[b][0] != boxes[b - 1][0]))
    fewest = [0]  # fewest[b]: the fewest trips that deliver every box before box b
    price = []  # price[b]: what starting a load at box b costs, before the part every start pays
    starts = deque()  # the starts still worth using, their prices rising from front to back
    earliest = 0
    for last in range(n):
        price.append(fewest[last] - changes[last])
        while starts and price[starts[-1]] >= price[last]:
            beaten = starts.pop()  # no cheaper than box last, and it stops fitting sooner
        starts.append(last)
        while last - earliest + 1 > max_boxes or weight_before[last + 1] - weight_before[earliest] > max_weight:
            earliest += 1
        while starts[0] < earliest:
            expired = starts.popleft()  # a load from here is over a limit, now and for every later box
        start = starts[0]
        fewest.append(total := price[start] + changes[last] + 2)
    return fewest[-1]
