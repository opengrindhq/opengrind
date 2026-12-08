def largest_set_size(first: list[int], second: list[int]) -> int:
    half = len(first) // 2
    first_values = set(first)
    second_values = set(second)
    shared = len(first_values & second_values)
    # Values that only one list has take one kept slot each, so those slots go first.
    only_first = min(len(first_values) - shared, half)
    only_second = min(len(second_values) - shared, half)
    # The slots left over in both lists can each hold one copy of a shared value.
    spare = (half - only_first) + (half - only_second)
    return only_first + only_second + min(shared, spare)
