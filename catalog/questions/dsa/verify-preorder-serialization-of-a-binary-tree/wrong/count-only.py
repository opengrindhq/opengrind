def is_valid_serialization(preorder: str) -> bool:
    # Wrong on purpose: compares the counts of # and real values, never the order.
    items = preorder.split(",")
    nulls = items.count("#")
    return nulls == len(items) - nulls + 1
