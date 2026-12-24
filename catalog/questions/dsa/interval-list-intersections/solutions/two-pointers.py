def interval_intersection(first_list: list[list[int]], second_list: list[list[int]]) -> list[list[int]]:
    i = j = 0
    result = []
    while i < len(first_list) and j < len(second_list):
        first, second = first_list[i], second_list[j]
        start = max(first[0], second[0])  # the later start
        end = min(first[1], second[1])  # the earlier end
        if start <= end:
            result.append([start, end])
        # The range that ends first cannot meet any later range from the other list.
        if first[1] < second[1]:
            i += 1
        else:
            j += 1
    return result
