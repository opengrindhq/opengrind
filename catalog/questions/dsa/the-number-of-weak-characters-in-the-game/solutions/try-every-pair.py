def number_of_weak_characters(properties):
    weak = 0
    for a, d in properties:
        for x, y in properties:
            if x > a and y > d:
                weak += 1
                break
    return weak
