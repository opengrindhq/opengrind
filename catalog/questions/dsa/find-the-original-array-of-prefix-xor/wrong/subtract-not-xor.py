def find_array(pref: list[int]) -> list[int]:
    # Wrong on purpose: subtracts the previous prefix instead of XORing it.
    arr = [pref[0]]
    for i in range(1, len(pref)):
        arr.append(pref[i] - pref[i - 1])
    return arr
