#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findNumbers(vector<int>& nums) {
        set<int> found;  // holds each number once, in increasing order
        for (int n : nums) {
            string digits = to_string(n);
            string missing;
            for (char d : {'1', '2', '3'}) {
                if (digits.find(d) == string::npos) missing += d;
            }
            if (missing.empty()) {
                found.insert(n);
            }
        }
        vector<int> answer(found.begin(), found.end());
        return answer;
    }
};
