def asteroid_collision(asteroids):
    # Wrong on purpose: on a tie, only the asteroid already in the row is destroyed.
    survivors = []
    for asteroid in asteroids:
        alive = True
        while alive and asteroid < 0 and survivors and survivors[-1] > 0:
            top = survivors[-1]
            if top < -asteroid:
                survivors.pop()
            elif top == -asteroid:
                survivors.pop()
            else:
                alive = False
        if alive:
            survivors.append(asteroid)
    return survivors
