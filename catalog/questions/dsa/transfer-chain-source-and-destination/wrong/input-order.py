def transfer_chain_ends(transfers: list[list[int]]) -> list[int]:
    # Wrong on purpose: assumes the transfers are already listed in chain order.
    return [transfers[0][0], transfers[-1][1]]
