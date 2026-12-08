def asteroids_destroyed(mass: int, asteroids: list[int]) -> bool:
    # Wrong on purpose: the asteroids are met in the order they were given.
    for a in asteroids:
        if a > mass:
            return False
        mass += a
    return True
