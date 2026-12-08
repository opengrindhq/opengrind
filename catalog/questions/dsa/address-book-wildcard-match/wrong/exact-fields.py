def address_match(addresses: list[list[str]], query: list[str]) -> bool:
    # Wrong on purpose: an empty query field is compared as text, so it only matches an empty stored field.
    for address in addresses:
        if all(q == a for q, a in zip(query, address)):
            return True
    return False
