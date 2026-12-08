#include <vector>
using namespace std;

class Solution {
public:
    vector<int> occurrencesOfElement(vector<int>& nums, vector<int>& queries, int x) {
        vector<int> positions;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (nums[i] == x) positions.push_back(i);
        }
        int count = positions.size();
        vector<int> answer;
        for (int q : queries) {
            answer.push_back(q <= count ? positions[q - 1] : -1);
        }
        return answer;
    }
};
