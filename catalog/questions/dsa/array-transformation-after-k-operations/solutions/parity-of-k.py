def transform_after_k(arr, k):
    if k == 0:
        return list(arr)
    largest = max(arr)
    smallest = min(arr)
    result = []
    for i, x in enumerate(arr):
        if k % 2 == 1:
            result.append(largest - x)   # the same as after one round
        else:
            result.append(x - smallest)  # the same as after two rounds
    return result
