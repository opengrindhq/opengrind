def asteroids_destroyed(mass: int, asteroids: list[int]) -> bool:
    # Wrong on purpose: the total of all the masses is compared with the largest asteroid, ignoring the order.
    return mass + sum(asteroids) >= max(asteroids)
