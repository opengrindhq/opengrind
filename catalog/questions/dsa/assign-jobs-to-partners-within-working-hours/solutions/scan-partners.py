def assign_jobs(partners, jobs):
    result = []
    for s, e in jobs:
        answer = -1
        for i, (start, end) in enumerate(partners):
            if start <= s and e <= end:
                answer = i
                break
        result.append(answer)
    return result
