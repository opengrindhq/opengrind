def min_costs(regular: list[int], express: list[int], express_cost: int) -> list[int]:
    on_regular = 0
    # Being on express at stop 0 means the switch fee is already paid.
    on_express = express_cost
    result = [0]
    for i in range(len(regular)):
        switched = on_regular + express_cost
        new_regular = min(on_regular, on_express) + regular[i]
        new_express = min(on_express, switched) + express[i]
        on_regular, on_express = new_regular, new_express
        result.append(min(on_regular, on_express))
    return result
