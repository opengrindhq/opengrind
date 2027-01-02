#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minMaxDifference(int num) {
        string digits = to_string(num);
        int largest = num, smallest = num;
        for (char old : digits) {
            for (char next = '0'; next <= '9'; next++) {
                string result = digits;
                replace(result.begin(), result.end(), old, next);  // every copy of old changes
                largest = max(largest, stoi(result));
                smallest = min(smallest, stoi(result));
            }
        }
        return largest - smallest;
    }
};
