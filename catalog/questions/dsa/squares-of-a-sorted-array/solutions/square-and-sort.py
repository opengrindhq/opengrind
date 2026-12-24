def sorted_squares(nums):
    squares = []
    for num in nums:
        square = num * num
        squares.append(square)
    result = sorted(squares)
    return result
