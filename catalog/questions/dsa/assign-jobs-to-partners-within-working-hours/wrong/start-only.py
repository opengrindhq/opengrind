def assign_jobs(partners, jobs):
    # Wrong on purpose: only checks that the partner is open when the job starts.
    result = []
    for s, e in jobs:
        found = -1
        for i, (start, end) in enumerate(partners):
            if start <= s < end:
                found = i
                break
        result.append(found)
    return result
