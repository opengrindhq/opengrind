def checkout_conversion_permille(session_ids: list[int], steps: list[int], flow_length: int) -> list[int]:
    # Wrong on purpose: counts events at each step, so repeat events from one session count again.
    counts = [0] * flow_length
    for step in steps:
        counts[step] += 1
    rates = []
    for start in range(flow_length - 1):
        here = counts[start]
        following = counts[start + 1]
        rates.append(1000 * following // here if here else 0)
    return rates
