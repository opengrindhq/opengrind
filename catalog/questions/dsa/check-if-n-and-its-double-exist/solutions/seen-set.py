def check_if_exist(arr: list[int]) -> bool:
    seen = set()
    for i in range(len(arr)):
        x = arr[i]
        twice = 2 * x
        even = x % 2 == 0
        half = x // 2  # only a real half when x is even
        if twice in seen or (even and half in seen):
            return True
        seen.add(x)  # added after asking, so x can't find itself
    return False
