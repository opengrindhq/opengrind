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
            char letter = s[i];
            int value = values[letter];
            int after = i + 1 < s.size() ? values[s[i + 1]] : 0;  // nothing follows the last letter
            int change = value < after ? -value : value;
            total += change;
        }
        return total;
    }
};
