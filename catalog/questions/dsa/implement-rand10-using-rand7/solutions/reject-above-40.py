class Solution:
    def __init__(self):
        pass

    def rand10(self):
        while True:
            a = rand7()
            b = rand7()
            x = (a - 1) * 7 + b  # every number from 1 to 49 is equally likely
            if x <= 40:  # four full rows of ten; 41 to 49 would be a short row
                return (x - 1) % 10 + 1
