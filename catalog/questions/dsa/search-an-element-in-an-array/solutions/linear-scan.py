def check_presence(arr: list[int], queries: list[int]) -> list[int]:
    out = []
    for x in queries:
        found = 0
        for v in arr:
            if v == x:
                found = 1
                break
        out.append(found)
    return out
