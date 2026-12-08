#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int romanToInt(string s) {
        unordered_map<char, int> values = {
            {'I', 1}, {'V', 5}, {'X', 10}, {'L', 50}, {'C', 100}, {'D', 500}, {'M', 1000}};
        int total = 0;
        for (size_t i = 0; i < s.size(); i++) {
            int value = values[s[i]];
            if (i + 1 < s.size() && value < values[s[i + 1]]) {
                total -= value;
            } else {
                total += value;
            }
        }
        return total;
    }
};
