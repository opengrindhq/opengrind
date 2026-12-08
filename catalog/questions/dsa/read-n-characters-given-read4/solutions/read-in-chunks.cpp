#include <algorithm>
using namespace std;

class Solution {
public:
    int read(char* buf, int n) {
        int total = 0;
        char chunk[4];
        while (total < n) {
            int count = read4(chunk);
            if (count == 0) break;
            int take = min(count, n - total);
            for (int j = 0; j < take; j++) buf[total + j] = chunk[j];
            total += take;
        }
        return total;
    }
};
