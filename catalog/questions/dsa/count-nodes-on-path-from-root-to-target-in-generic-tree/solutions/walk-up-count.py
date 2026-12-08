def count_path_to_target(parents, target):
    count = 1
    node = target
    while parents[node] != -1:
        count += 1
        node = parents[node]
    return count
