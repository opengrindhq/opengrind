def count_visited_nodes(edges):
    answer = []
    for start in range(len(edges)):
        seen = set()
        node = start
        while node not in seen:
            seen.add(node)
            node = edges[node]
        answer.append(len(seen))
    return answer
