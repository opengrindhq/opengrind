def check(args, expected, actual):
    # Any trade that leaves both totals equal is right, and the boxes must come from the right people.
    alice, bob = args["alice_sizes"], args["bob_sizes"]
    if not isinstance(actual, list) or len(actual) != 2:
        return False
    a, b = actual
    if a not in alice or b not in bob:
        return False
    return sum(alice) - a + b == sum(bob) - b + a
