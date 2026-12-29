#include <vector>
using namespace std;

class Solution {
public:
    vector<int> occurrencesOfElement(vector<int>& nums, vector<int>& queries, int x) {
        vector<int> answer;
        for (int q : queries) {
            int seen = 0;
            int found = -1;
            for (int i = 0; i < (int)nums.size(); i++) {
                if (nums[i] == x) {
                    seen++;
                    if (seen == q) {
                        found = i;
                        break;
                    }
                }
            }
            answer.push_back(found);
        }
        return answer;
    }
};
