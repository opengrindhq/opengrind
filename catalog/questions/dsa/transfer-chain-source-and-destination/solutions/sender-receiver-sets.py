def transfer_chain_ends(transfers: list[list[int]]) -> list[int]:
    senders = set()
    receivers = set()
    for a, b in transfers:
        senders.add(a)
        receivers.add(b)
    start = end = -1
    for s in senders:
        if s not in receivers:
            start = s  # no transfer reaches this account
    for r in receivers:
        if r not in senders:
            end = r  # no transfer leaves this account
    return [start, end]
