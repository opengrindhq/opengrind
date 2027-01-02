def get_min_swaps(num: str, k: int) -> int:
    # Make every arrangement once: put each digit into every gap of the shorter ones.
    made = {""}
    for digit in num:
        grown = set()
        for part in made:
            for p in range(len(part) + 1):
                grown.add(part[:p] + digit + part[p:])
        made = grown
    order = sorted(made)

    # The kth one that is larger than num.
    target = ""
    count = 0
    for candidate in order:
        if candidate > num:
            count += 1
        if count == k:
            target = candidate
            break

    # Everything one swap away, then two swaps away, until the target turns up.
    layers = [[num]]
    seen = {num}
    swaps = 0
    while target not in layers[swaps]:
        reached = []
        for arrangement in layers[swaps]:
            for p in range(len(num) - 1):
                swapped = arrangement[:p] + arrangement[p + 1] + arrangement[p] + arrangement[p + 2:]
                if swapped not in seen:
                    seen.add(swapped)
                    reached.append(swapped)
        layers.append(reached)
        swaps += 1
    return swaps
