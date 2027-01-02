import bisect


def least_greater_element(arr: list[int]) -> list[int]:
    seen = []
    result = [-1] * len(arr)
    for i in range(len(arr) - 1, -1, -1):
        place = bisect.bisect_right(seen, arr[i])
        if place < len(seen):
            result[i] = seen[place]
        seen.insert(place, arr[i])
    return result
