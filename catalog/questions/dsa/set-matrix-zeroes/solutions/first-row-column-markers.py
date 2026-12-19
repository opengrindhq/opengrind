def set_zeroes(matrix):
    m, n = len(matrix), len(matrix[0])
    # Save the top row's and the left column's own zeros before any marker is written over them.
    top_zero = False
    for j in range(n):
        if matrix[0][j] == 0:
            top_zero = True
    left_zero = False
    for i in range(m):
        if matrix[i][0] == 0:
            left_zero = True
    # An inner zero writes a marker: 0 in its row's left cell and at its column's top.
    for i in range(1, m):
        for j in range(1, n):
            if matrix[i][j] == 0:
                matrix[i][0] = 0
                matrix[0][j] = 0
    # Clear the inner cells by the markers alone.
    for i in range(1, m):
        for j in range(1, n):
            if matrix[i][0] == 0 or matrix[0][j] == 0:
                matrix[i][j] = 0
    # The markers are read; now the top row and the left column can be cleared.
    if top_zero:
        for j in range(n):
            matrix[0][j] = 0
    if left_zero:
        for i in range(m):
            matrix[i][0] = 0
