def transform_after_k(arr, k):
    values = list(arr)
    for round_no in range(1, k + 1):
        largest = max(values)
        values = [largest - x for x in values]  # a new list: every entry uses the same largest
    return values
