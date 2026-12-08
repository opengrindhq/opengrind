def asteroids_destroyed(mass: int, asteroids: list[int]) -> bool:
    # Wrong on purpose: each asteroid is compared with the starting mass, as if the planet never grew.
    return all(a <= mass for a in asteroids)
