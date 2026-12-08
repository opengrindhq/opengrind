def is_valid_serialization(preorder: str) -> bool:
    waiting = 1  # the place for the root
    for item in preorder.split(","):
        if waiting == 0:
            return False  # an item with nowhere to go
        waiting -= 1  # this item fills one waiting place
        if item != "#":
            waiting += 2  # a real value opens places for its two children
    return waiting == 0
