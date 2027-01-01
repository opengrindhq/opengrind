def largest_set_size(first: list[int], second: list[int]) -> int:
    half = len(first) // 2
    first_values = set(first)
    second_values = set(second)
    shared = 0
    for value in first_values:
        if value in second_values:
            shared += 1
    own_first = len(first_values) - shared
    own_second = len(second_values) - shared
    # A value only one list has can be kept nowhere else, so these fill the places first.
    kept_first = min(own_first, half)
    kept_second = min(own_second, half)
    # A shared value can use a leftover place in either list.
    spare = (half - kept_first) + (half - kept_second)
    kept_shared = min(shared, spare)
    return kept_first + kept_second + kept_shared
