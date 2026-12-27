def contains_value(values: list[int], k: int) -> int:
    def at(i):
        try:
            return values[i]
        except IndexError:
            return None

    i = 0
    while True:
        value = at(i)
        if value is None or value >= k:  # past the end, or no later value can be k
            break
        i += 1
    return 1 if value == k else 0
