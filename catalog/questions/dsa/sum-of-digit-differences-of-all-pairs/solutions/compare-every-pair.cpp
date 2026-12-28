#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long sumDigitDifferences(vector<int>& nums) {
        vector<string> digits;
        for (int x : nums) digits.push_back(to_string(x));
        long long total = 0;
        for (size_t i = 0; i < digits.size(); i++) {
            for (size_t j = i + 1; j < digits.size(); j++) {
                const string& first = digits[i];
                const string& second = digits[j];
                int distance = 0;
                for (size_t k = 0; k < first.size(); k++) {
                    if (first[k] != second[k]) distance++;
                }
                total += distance;
            }
        }
        return total;
    }
};
