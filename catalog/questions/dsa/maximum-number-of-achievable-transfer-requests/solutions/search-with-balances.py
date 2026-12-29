def maximum_requests(n: int, requests: list[list[int]]) -> int:
    balance = [0] * n  # employees arriving minus employees leaving, per building
    unbalanced = 0  # how many buildings have a balance other than zero
    best = 0

    def move(building: int, step: int) -> None:
        nonlocal unbalanced
        before = balance[building]
        after = before + step
        if before == 0 and after != 0:
            unbalanced += 1
        elif before != 0 and after == 0:
            unbalanced -= 1
        balance[building] = after

    def search(index: int, granted: int) -> None:
        nonlocal best
        if index == len(requests):
            even = unbalanced == 0  # one comparison instead of a look at every building
            if even:
                best = max(best, granted)
            return
        origin, target = requests[index]
        move(origin, -1)  # grant the request
        move(target, 1)
        search(index + 1, granted + 1)
        move(target, -1)  # undo it, then skip it
        move(origin, 1)
        search(index + 1, granted)

    search(0, 0)
    return best
