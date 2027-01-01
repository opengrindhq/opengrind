def checkout_conversion_permille(session_ids: list[int], steps: list[int], flow_length: int) -> list[int]:
    seen = [set() for _ in range(flow_length)]
    for session, step in zip(session_ids, steps):
        # A set keeps one copy, so a repeat changes nothing.
        seen[step].add(session)
    rates = []
    for start in range(flow_length - 1):
        here = len(seen[start])
        following = len(seen[start + 1])
        rates.append(1000 * following // here if here else 0)
    return rates
