#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countSuitableSweets(vector<int>& sweet, vector<int>& expiry, vector<vector<int>>& queries) {
        int n = sweet.size();
        vector<int> answers;
        for (auto& query : queries) {
            int x = query[0], y = query[1];
            int count = 0;
            for (int i = 0; i < n; i++) {
                if (sweet[i] >= x && expiry[i] > y) count++;
            }
            answers.push_back(count);
        }
        return answers;
    }
};
