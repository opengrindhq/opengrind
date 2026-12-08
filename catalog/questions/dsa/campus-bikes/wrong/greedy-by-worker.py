def assign_bikes(workers, bikes):
    # Wrong on purpose: each worker in turn takes its nearest free bike.
    taken = set()
    answer = []
    for wx, wy in workers:
        best = min(
            (j for j in range(len(bikes)) if j not in taken),
            key=lambda j: (abs(wx - bikes[j][0]) + abs(wy - bikes[j][1]), j),
        )
        taken.add(best)
        answer.append(best)
    return answer
