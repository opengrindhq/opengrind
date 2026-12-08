def min_costs(regular: list[int], express: list[int], express_cost: int) -> list[int]:
    # Wrong on purpose: every express ride is charged the switch fee again, even when already on express.
    regular_cost = 0
    express_route = express_cost
    result = [0]
    for i in range(len(regular)):
        new_regular = min(regular_cost, express_route) + regular[i]
        new_express = regular_cost + express_cost + express[i]
        regular_cost, express_route = new_regular, new_express
        result.append(min(regular_cost, express_route))
    return result
