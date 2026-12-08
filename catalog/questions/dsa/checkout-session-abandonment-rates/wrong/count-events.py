def checkout_conversion_permille(session_ids: list[int], steps: list[int], flow_length: int) -> list[int]:
    # Wrong on purpose: counts events at each step, so repeat events from one session count again.
    counts = [0] * flow_length
    for step in steps:
        counts[step] += 1
    return [1000 * counts[i + 1] // counts[i] if counts[i] else 0 for i in range(flow_length - 1)]
