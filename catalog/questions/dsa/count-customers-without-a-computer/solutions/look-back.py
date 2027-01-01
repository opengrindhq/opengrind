def count_turned_away(arr: list[int], k: int) -> int:
    seated = []
    turned = 0
    for i in range(len(arr)):
        v = arr[i]
        arrived = False
        checked = 0
        for j in range(i):
            checked += 1
            if arr[j] == v:
                arrived = True
                break
        if not arrived:
            if len(seated) < k:
                seated.append(v)
            else:
                turned += 1
        elif v in seated:
            seated.remove(v)
    return turned
