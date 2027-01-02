#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findNumbers(vector<int>& nums) {
        vector<int> kept;
        for (int n : nums) {
            string digits = to_string(n);
            string missing;
            for (char d : {'1', '2', '3'}) {
                if (digits.find(d) == string::npos) missing += d;
            }
            if (missing.empty()) {
                size_t at = 0;
                while (at < kept.size() && kept[at] != n) at++;
                if (at == kept.size()) kept.push_back(n);
            }
        }
        vector<int> answer = kept;
        sort(answer.begin(), answer.end());
        return answer;
    }
};
