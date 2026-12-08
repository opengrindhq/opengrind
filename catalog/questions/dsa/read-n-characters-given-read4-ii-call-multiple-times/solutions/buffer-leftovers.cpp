class Solution {
public:
    int read(char* buf, int n) {
        int i = 0;
        while (i < n) {
            if (at == count) {
                count = read4(chunk);
                at = 0;
                if (count == 0) break;
            }
            buf[i++] = chunk[at++];
        }
        return i;
    }

private:
    char chunk[4];
    int at = 0, count = 0;
};
