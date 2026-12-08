class Solution:
    def read(self, buf, n):
        # One read4 per call, and only the characters of that chunk are returned.
        chunk = [""] * 4
        count = read4(chunk)
        take = min(count, n)
        for k in range(take):
            buf[k] = chunk[k]
        return take
