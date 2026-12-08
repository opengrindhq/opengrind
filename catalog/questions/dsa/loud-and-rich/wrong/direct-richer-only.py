def loud_and_rich(richer, quiet):
    # Wrong on purpose: compares only the people directly richer than each person, not their answers.
    n = len(quiet)
    answer = list(range(n))
    for a, b in richer:
        if quiet[a] < quiet[answer[b]]:
            answer[b] = a
    return answer
