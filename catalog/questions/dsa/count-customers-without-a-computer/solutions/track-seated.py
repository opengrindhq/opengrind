def count_turned_away(arr: list[int], k: int) -> int:
    arrived = set()
    seated = set()
    turned = 0
    for v in arr:
        if v not in arrived:
            arrived.add(v)
            if len(seated) < k:
                seated.add(v)
            else:
                turned += 1
        else:
            seated.discard(v)
    return turned
