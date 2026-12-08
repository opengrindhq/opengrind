def find_array(pref: list[int]) -> list[int]:
    # Wrong on purpose: XORs with the previous element instead of the previous prefix.
    arr = [pref[0]]
    for i in range(1, len(pref)):
        arr.append(pref[i] ^ arr[i - 1])
    return arr
