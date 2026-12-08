def min_costs(regular: list[int], express: list[int], express_cost: int) -> list[int]:
    regular_cost = 0
    # Switching at stop 0 costs the fee, so the express route starts at express_cost.
    express_route = express_cost
    result = [0]
    for i in range(len(regular)):
        new_regular = min(regular_cost, express_route) + regular[i]
        new_express = min(express_route, regular_cost + express_cost) + express[i]
        regular_cost, express_route = new_regular, new_express
        result.append(min(regular_cost, express_route))
    return result
