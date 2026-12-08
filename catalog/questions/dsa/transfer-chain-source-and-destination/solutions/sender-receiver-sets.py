def transfer_chain_ends(transfers: list[list[int]]) -> list[int]:
    senders = {a for a, _ in transfers}
    receivers = {b for _, b in transfers}
    start = (senders - receivers).pop()
    end = (receivers - senders).pop()
    return [start, end]
