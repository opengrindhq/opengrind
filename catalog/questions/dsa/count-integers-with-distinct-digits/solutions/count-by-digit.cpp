#include <string>
using namespace std;

class Solution {
public:
    int countDistinctDigitNumbers(int n) {
        string digits = to_string(n);
        int length = digits.size();
        int shorter = 0;
        for (int size = 1; size < length; size++) {
            int group = 9 * arrangements(9, size - 1);
            shorter += group;
        }
        int total = shorter;
        bool used[10] = {false};
        for (int pos = 0; pos < length; pos++) {
            int current = digits[pos] - '0';
            int low = pos == 0 ? 1 : 0;
            int choices = 0;
            for (int digit = low; digit < current; digit++) {
                if (!used[digit]) choices++;
            }
            int places = length - pos - 1;
            int ways = arrangements(9 - pos, places);
            int block = choices * ways;
            total += block;
            if (used[current]) return total;
            used[current] = true;
        }
        return total + 1;
    }

private:
    int arrangements(int unused, int places) {
        int ways = 1;
        for (int step = 0; step < places; step++) {
            if (unused - step <= 0) return 0;
            ways *= unused - step;
        }
        return ways;
    }
};
