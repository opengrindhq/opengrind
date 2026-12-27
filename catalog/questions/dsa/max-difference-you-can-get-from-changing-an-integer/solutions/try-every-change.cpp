#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxDiff(int num) {
        string s = to_string(num);
        int high = num, low = num;
        for (char x : s) {
            // Keeping x as it is gives num, so these start there.
            int smallest = num, largest = num;
            for (char y = '0'; y <= '9'; y++) {
                string result = s;
                replace(result.begin(), result.end(), x, y);
                // A result that starts with 0 is not allowed.
                if (result[0] == '0') continue;
                int value = stoi(result);
                smallest = min(smallest, value);
                largest = max(largest, value);
            }
            low = min(low, smallest);
            high = max(high, largest);
        }
        return high - low;
    }
};
