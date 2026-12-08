def is_valid_serialization(preorder: str) -> bool:
    # Wrong on purpose: one left-to-right scan, never stepping back after a collapse.
    items = preorder.split(",")
    i = 0
    while i + 2 < len(items):
        if items[i] != "#" and items[i + 1] == "#" and items[i + 2] == "#":
            items[i:i + 3] = ["#"]
        i += 1
    return items == ["#"]
