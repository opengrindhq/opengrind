def find_array(pref: list[int]) -> list[int]:
    arr = []
    for i in range(len(pref)):
        # XOR every element found so far, then pick the element that turns that value into pref[i].
        running = 0
        for x in arr:
            running ^= x
        element = pref[i] ^ running
        arr.append(element)
    return arr
