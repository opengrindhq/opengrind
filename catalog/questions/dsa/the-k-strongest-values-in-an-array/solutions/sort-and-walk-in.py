def get_strongest(arr: list[int], k: int) -> list[int]:
    ordered = sorted(arr)
    centre = ordered[(len(ordered) - 1) // 2]
    left, right = 0, len(ordered) - 1
    picked = []
    while len(picked) < k:
        # On a distance tie the right end holds the bigger value, so it is the stronger one.
        if abs(ordered[right] - centre) >= abs(ordered[left] - centre):
            picked.append(ordered[right])
            right -= 1
        else:
            picked.append(ordered[left])
            left += 1
    return picked
