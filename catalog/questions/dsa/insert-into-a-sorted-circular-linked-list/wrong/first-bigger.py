def insert_into_circle(circle, insert_val):
    # Wrong on purpose: insert before the first larger value counting from the start, else at the end.
    for k, value in enumerate(circle):
        if value > insert_val:
            return circle[:k] + [insert_val] + circle[k:]
    return circle + [insert_val]
