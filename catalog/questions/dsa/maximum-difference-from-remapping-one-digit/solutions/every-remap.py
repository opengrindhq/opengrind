def min_max_difference(num: int) -> int:
    digits = str(num)
    largest = smallest = num
    for old in digits:
        results = []
        for new in "0123456789":
            result = digits.replace(old, new)  # every copy of old changes
            results.append(result)
            largest = max(largest, int(result))
            smallest = min(smallest, int(result))
    return largest - smallest
