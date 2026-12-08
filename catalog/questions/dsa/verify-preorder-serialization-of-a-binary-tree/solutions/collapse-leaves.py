def is_valid_serialization(preorder: str) -> bool:
    items = preorder.split(",")
    collapsed = True
    while collapsed and len(items) > 1:
        collapsed = False
        for i in range(len(items) - 2):
            if items[i] != "#" and items[i + 1] == "#" and items[i + 2] == "#":
                items[i:i + 3] = ["#"]  # a leaf becomes one empty place
                collapsed = True
                break
    return items == ["#"]
