def checkout_conversion_permille(session_ids: list[int], steps: list[int], flow_length: int) -> list[int]:
    seen = [set() for _ in range(flow_length)]
    for session, step in zip(session_ids, steps):
        seen[step].add(session)
    counts = [len(s) for s in seen]
    return [1000 * counts[i + 1] // counts[i] if counts[i] else 0 for i in range(flow_length - 1)]
