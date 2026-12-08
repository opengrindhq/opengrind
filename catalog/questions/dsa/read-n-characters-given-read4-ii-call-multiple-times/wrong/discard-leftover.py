class Solution:
    def read(self, buf, n):
        # Copies what this call needs from each chunk, and drops the rest of the last chunk it read.
        i = 0
        while i < n:
            chunk = [""] * 4
            count = read4(chunk)
            if count == 0:
                break
            for k in range(min(count, n - i)):
                buf[i] = chunk[k]
                i += 1
        return i
