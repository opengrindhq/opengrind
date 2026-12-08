def most_cost_efficient_car(petrol: list[int], diesel: list[int]) -> int:
    # Wrong on purpose: fuel is counted in whole litres, so any fraction is dropped.
    def total(car):
        price, maintenance, km_per_litre, fuel_price, km_per_month = car
        return price + 6 * maintenance + (6 * km_per_month // km_per_litre) * fuel_price
    a, b = total(petrol), total(diesel)
    if a < b:
        return 0
    if a > b:
        return 1
    return -1
