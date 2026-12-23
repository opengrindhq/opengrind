def my_sqrt(x):
    root = 0
    while True:
        guess = root + 1
        square = guess * guess
        if square > x:
            return root
        root = guess
