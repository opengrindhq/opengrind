def count_visited_nodes(edges):
    answer = []
    for start in range(len(edges)):
        position = {}
        node = start
        steps = 0
        while node not in position:
            position[node] = steps
            steps += 1
            node = edges[node]
        # Counts only the loop the walk ends up on, and forgets the steps before it.
        answer.append(steps - position[node])
    return answer
