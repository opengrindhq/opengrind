def equations_possible(equations: list[str]) -> bool:
    # Wrong on purpose: only compares the two letters of each != with the == equations written directly.
    same = {(eq[0], eq[3]) for eq in equations if eq[1] == "="}
    same |= {(b, a) for a, b in same}
    for eq in equations:
        if eq[1] == "!" and (eq[0] == eq[3] or (eq[0], eq[3]) in same):
            return False
    return True
