def array_rank_transform(arr):
    return [1 + len({other for other in arr if other < value}) for value in arr]
