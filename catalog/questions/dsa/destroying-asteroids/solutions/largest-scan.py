def asteroids_destroyed(mass: int, asteroids: list[int]) -> bool:
    current = mass
    remaining = list(range(len(asteroids)))  # positions of the asteroids left
    while remaining:
        # Look at every asteroid left. Take the largest one the planet can beat right now.
        best = -1
        for i in remaining:
            if asteroids[i] <= current and (best == -1 or asteroids[i] > asteroids[best]):
                best = i
        if best == -1:
            return False
        remaining.remove(best)
        current += asteroids[best]
    return True
