#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> separateDigits(vector<int>& nums) {
        vector<int> answer;
        for (int x : nums) {
            string text = to_string(x);
            for (char c : text) answer.push_back(c - '0');
        }
        return answer;
    }
};
