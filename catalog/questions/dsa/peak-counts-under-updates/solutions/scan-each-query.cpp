#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countOfPeaks(vector<int>& nums, vector<vector<int>>& queries) {
        vector<int> values = nums;
        vector<int> answer;
        for (vector<int>& query : queries) {
            int kind = query[0], a = query[1], b = query[2];
            if (kind == 1) {
                int count = 0;
                // Only indices strictly inside the range have both neighbours in it.
                for (int i = a + 1; i < b; i++) {
                    int before = values[i - 1], here = values[i], after = values[i + 1];
                    int found = before < here && here > after ? 1 : 0;
                    count += found;
                }
                answer.push_back(count);
            } else {
                values[a] = b;
            }
        }
        return answer;
    }
};
