def checkout_conversion_permille(session_ids: list[int], steps: list[int], flow_length: int) -> list[int]:
    reached = [0] * flow_length
    for i in range(len(steps)):
        session, step = session_ids[i], steps[i]
        repeat = False
        for earlier in range(i):
            if session_ids[earlier] == session and steps[earlier] == step:
                repeat = True
                break
        if not repeat:
            reached[step] += 1
    rates = []
    for start in range(flow_length - 1):
        here = reached[start]
        following = reached[start + 1]
        rates.append(1000 * following // here if here else 0)
    return rates
