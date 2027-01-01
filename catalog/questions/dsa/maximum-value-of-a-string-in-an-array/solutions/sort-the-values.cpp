#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumValue(vector<string>& strs) {
        vector<int> values;
        for (const string& s : strs) {
            bool digitsOnly = all_of(s.begin(), s.end(), [](char c) { return c >= '0' && c <= '9'; });
            int value = digitsOnly ? stoi(s) : (int)s.size();
            values.push_back(value);
        }
        sort(values.begin(), values.end());
        return values.back();
    }
};
