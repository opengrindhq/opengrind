def num_buses_to_destination(routes, source, target):
    # Wrong on purpose: assumes two rides are always enough.
    if source == target:
        return 0
    from_source = [stops for stops in routes if source in stops]
    if any(target in stops for stops in from_source):
        return 1
    reachable = {s for stops in from_source for s in stops}
    if any(target in stops and not reachable.isdisjoint(stops) for stops in routes):
        return 2
    return -1
