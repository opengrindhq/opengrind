def max_genetic_difference(parents, queries):
    answers = []
    for node, val in queries:
        best = 0
        climb = node
        while climb != -1:
            p = climb
            diff = val ^ p
            best = max(best, diff)
            climb = parents[p]
        answers.append(best)
    return answers
