def address_match(addresses: list[list[str]], query: list[str]) -> bool:
    for address in addresses:
        if all(q == "" or q == a for q, a in zip(query, address)):
            return True
    return False
