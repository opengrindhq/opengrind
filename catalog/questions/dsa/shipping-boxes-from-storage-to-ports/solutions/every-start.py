def min_trips(boxes, ports_count, max_boxes, max_weight):
    fewest = [0]  # fewest[b]: the fewest trips that deliver every box before box b
    for last in range(len(boxes)):
        legs = [float("inf")] * (last + 1)  # legs[first]: the trips of a load holding boxes first to last
        trips = 2  # out to the first port, and back from the last one
        weight = 0
        for first in range(last, -1, -1):
            weight += boxes[first][1]
            if last - first + 1 > max_boxes or weight > max_weight:
                break
            if first < last and boxes[first][0] != boxes[first + 1][0]:
                trips += 1
            legs[first] = trips
        totals = [before + load for before, load in zip(fewest, legs)]
        start = totals.index(min(totals))  # the cheapest first box for the last load
        fewest.append(totals[start])
    return fewest[-1]
