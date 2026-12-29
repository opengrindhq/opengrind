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
            int entry = q - 1;
            int found = q <= count ? positions[entry] : -1;
            answer.push_back(found);
        }
        return answer;
    }
};
