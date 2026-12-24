def assign_bikes(workers, bikes):
    # Wrong on purpose: each worker in turn takes its nearest free bike.
    taken = set()
    answer = []
    for i, (wx, wy) in enumerate(workers):
        distance, best = min(
            (abs(wx - bikes[j][0]) + abs(wy - bikes[j][1]), j) for j in range(len(bikes)) if j not in taken
        )
        taken.add(best)
        answer.append(best)
    return answer
