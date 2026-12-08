def count_path_to_target(parents, target):
    # Wrong on purpose: stops when the parent is 0, so the root itself is never counted.
    count = 0
    node = target
    while parents[node] > 0:
        count += 1
        node = parents[node]
    return count + 1
