def find_array(pref: list[int]) -> list[int]:
    # Wrong on purpose: the same formula runs at position 0, so pref[-1] is XORed into the first element.
    return [pref[i] ^ pref[i - 1] for i in range(len(pref))]
