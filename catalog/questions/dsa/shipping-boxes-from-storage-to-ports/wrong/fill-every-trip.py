def min_trips(boxes, ports_count, max_boxes, max_weight):
    # Wrong on purpose: every trip takes as many boxes from the front as the ship can carry.
    total = 0
    i = 0
    n = len(boxes)
    while i < n:
        load_weight = 0
        count = 0
        j = i
        while j < n and count < max_boxes and load_weight + boxes[j][1] <= max_weight:
            load_weight += boxes[j][1]
            count += 1
            j += 1
        total += 2 + sum(1 for k in range(i + 1, j) if boxes[k][0] != boxes[k - 1][0])
        i = j
    return total
