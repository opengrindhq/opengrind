def min_number_of_frogs(croak_of_frogs: str) -> int:
    # progress[f] is how many letters of its current call frog f has printed; 0 means it is free.
    progress = []
    for ch in croak_of_frogs:
        s = "croak".index(ch)
        frog = 0
        while frog < len(progress) and progress[frog] != s:
            frog += 1
        if frog == len(progress):
            if s != 0:
                return -1
            progress.append(0)
        progress[frog] = (s + 1) % 5
    if any(p != 0 for p in progress):
        return -1
    return len(progress)
