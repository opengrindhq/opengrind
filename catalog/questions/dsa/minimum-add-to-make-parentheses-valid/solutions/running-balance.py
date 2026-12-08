def min_add_to_make_valid(s: str) -> int:
    waiting = 0      # opening brackets still waiting for a closing partner
    inserted = 0     # closing brackets that found nothing waiting
    for ch in s:
        if ch == "(":
            waiting += 1
        elif waiting:
            waiting -= 1
        else:
            inserted += 1
    return inserted + waiting
