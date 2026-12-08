def min_number_of_frogs(croak_of_frogs: str) -> int:
    # Each frog is kept as how many letters of its current call it has printed; 0 means it is free.
    progress = []
    for ch in croak_of_frogs:
        s = "croak".index(ch)
        for i in range(len(progress)):
            if progress[i] == s:
                progress[i] = (s + 1) % 5
                break
        else:
            if s != 0:
                return -1
            progress.append(1)
    if any(p != 0 for p in progress):
        return -1
    return len(progress)
