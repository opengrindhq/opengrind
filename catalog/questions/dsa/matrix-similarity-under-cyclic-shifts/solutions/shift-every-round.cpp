class Solution {
public:
    bool areSimilar(vector<vector<int>>& mat, int k) {
        vector<vector<int>> now = mat;
        for (int rounds = 1; rounds <= k; rounds++) {
            for (int i = 0; i < (int)now.size(); i++) {
                vector<int>& row = now[i];
                if (i % 2 == 0) {
                    rotate(row.begin(), row.begin() + 1, row.end());  // the first value goes round to the end
                } else {
                    rotate(row.begin(), row.end() - 1, row.end());  // the last value goes round to the front
                }
            }
        }
        return now == mat;
    }
};
