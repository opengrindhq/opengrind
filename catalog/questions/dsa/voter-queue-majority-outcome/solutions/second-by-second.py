def election_outcome(queue: str) -> str:
    n = len(queue)
    a_row = queue.replace('B', '-')  # only the A supporters
    b_row = queue.replace('A', '-')  # only the B supporters
    outcome = list(queue)
    waiting = [i for i in range(n) if queue[i] == '-']
    second = 0
    while waiting and second < n - 1:
        second += 1
        a_row = a_row[1:] + '-'   # every A supporter moves one place left
        b_row = '-' + b_row[:-1]  # every B supporter moves one place right
        still = []
        for i in waiting:
            a_here = a_row[i] == 'A'
            b_here = b_row[i] == 'B'
            if a_here and b_here:
                outcome[i] = 'tie'
            elif a_here:
                outcome[i] = 'A'
            elif b_here:
                outcome[i] = 'B'
            else:
                still.append(i)
        waiting = still
    a = outcome.count('A')
    b = outcome.count('B')
    if a > b:
        return 'A'
    if b > a:
        return 'B'
    return 'TIE'
