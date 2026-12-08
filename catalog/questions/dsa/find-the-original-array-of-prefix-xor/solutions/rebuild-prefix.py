def find_array(pref: list[int]) -> list[int]:
    arr = []
    for i in range(len(pref)):
        # Recompute the running XOR of every element found so far, then pick the element that brings it to pref[i].
        running = 0
        for x in arr:
            running ^= x
        arr.append(pref[i] ^ running)
    return arr
