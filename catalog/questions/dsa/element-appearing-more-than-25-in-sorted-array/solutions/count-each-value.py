def find_special_integer(arr):
    # Counts each distinct value by walking the whole array. Correct, but slow on long arrays.
    needed = len(arr) / 4
    for value in set(arr):
        count = 0
        for x in arr:
            if x == value:
                count += 1
        if count > needed:
            return value
