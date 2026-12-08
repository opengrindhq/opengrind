def asteroids_destroyed(mass: int, asteroids: list[int]) -> bool:
    for a in sorted(asteroids):
        if a > mass:
            return False
        mass += a
    return True
