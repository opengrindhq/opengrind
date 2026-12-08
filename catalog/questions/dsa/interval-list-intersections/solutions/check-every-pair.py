def interval_intersection(first_list, second_list):
    result = []
    for a_start, a_end in first_list:
        for b_start, b_end in second_list:
            lo = max(a_start, b_start)
            hi = min(a_end, b_end)
            if lo <= hi:
                result.append([lo, hi])
    return result
