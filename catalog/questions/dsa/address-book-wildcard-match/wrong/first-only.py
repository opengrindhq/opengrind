def address_match(addresses: list[list[str]], query: list[str]) -> bool:
    # Wrong on purpose: only the first stored address is checked, and the answer is taken from it alone.
    address = addresses[0]
    return all(q == "" or q == a for q, a in zip(query, address))
