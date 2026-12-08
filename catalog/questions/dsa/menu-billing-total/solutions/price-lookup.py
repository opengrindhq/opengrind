def menu_billing_total(codes: list[str], names: list[str], prices: list[int], order: list[str]) -> int:
    price_of = {code: price for code, price in zip(codes, prices)}
    total = sum(price_of[code] for code in order)
    if total < 300:
        total += 50
    return total
