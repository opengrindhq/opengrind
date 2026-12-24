def interval_intersection(first_list: list[list[int]], second_list: list[list[int]]) -> list[list[int]]:
    result = []
    for first in first_list:
        for second in second_list:
            start = max(first[0], second[0])  # the later start
            end = min(first[1], second[1])  # the earlier end
            if start <= end:
                result.append([start, end])
    return result
