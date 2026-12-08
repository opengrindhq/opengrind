class Solution:
    def __init__(self):
        pass

    def rand10(self):
        x = (rand7() - 1) * 7 + rand7()
        return (x - 1) % 10 + 1
