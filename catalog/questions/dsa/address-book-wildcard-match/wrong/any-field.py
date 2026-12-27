def address_match(addresses: list[list[str]], query: list[str]) -> bool:
    # Wrong on purpose: one equal field is enough, instead of every non-empty query field being equal.
    for address in addresses:
        if any(q != "" and q == a for q, a in zip(query, address)):
            return True
    return False
