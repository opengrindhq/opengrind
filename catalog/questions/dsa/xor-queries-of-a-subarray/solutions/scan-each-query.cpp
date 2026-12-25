#include <vector>
using namespace std;

class Solution {
public:
    vector<int> xorQueries(vector<int>& arr, vector<vector<int>>& queries) {
        vector<int> answers;
        for (auto& query : queries) {
            int left = query[0], right = query[1];
            int value = 0;
            for (int i = left; i <= right; i++) {
                value ^= arr[i];
            }
            answers.push_back(value);
        }
        return answers;
    }
};
