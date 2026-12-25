def find_array(pref: list[int]) -> list[int]:
    arr = [pref[0]]
    for i in range(1, len(pref)):
        previous = pref[i - 1]
        element = pref[i] ^ previous
        arr.append(element)
    return arr
