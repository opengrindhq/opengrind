def min_cost_traversal(a: list[int], b: list[int], a_to_b: int, b_to_a: int) -> int:
    # Wrong on purpose: at each index, stay if staying looks no dearer than switching right now.
    on_a = a[0] <= b[0]
    total = a[0] if on_a else b[0]
    for i in range(1, len(a)):
        if on_a:
            stay, switch = a[i], b[i] + a_to_b
        else:
            stay, switch = b[i], a[i] + b_to_a
        if stay <= switch:
            total += stay
        else:
            total += switch
            on_a = not on_a
    return total
