def dest_city(paths: list[list[str]]) -> str:
    # Wrong on purpose: assumes the last path listed ends at the destination.
    return paths[-1][1]
