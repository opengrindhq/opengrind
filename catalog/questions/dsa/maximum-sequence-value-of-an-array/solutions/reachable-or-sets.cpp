#include <vector>
using namespace std;

class Solution {
public:
    int maxValue(vector<int>& nums, int k) {
        int n = nums.size();
        vector<vector<bool>> left = reachable(nums, k);
        vector<int> rev(nums.rbegin(), nums.rend());
        vector<vector<bool>> right = reachable(rev, k);
        int best = 0;
        for (int p = 0; p + 1 < n; p++) {
            const vector<bool>& aSet = left[p];
            const vector<bool>& bSet = right[n - p - 2];
            for (int a = 0; a < 128; a++) {
                if (!aSet[a]) continue;
                for (int b = 0; b < 128; b++)
                    if (bSet[b]) best = max(best, a ^ b);
            }
        }
        return best;
    }

private:
    // out[i][v] is true when some k elements chosen from seq[0..i] have OR v.
    vector<vector<bool>> reachable(const vector<int>& seq, int k) {
        vector<vector<bool>> reach(k + 1, vector<bool>(128, false));
        reach[0][0] = true;
        vector<vector<bool>> out;
        for (int x : seq) {
            for (int c = k; c >= 1; c--)
                for (int v = 0; v < 128; v++)
                    if (reach[c - 1][v]) reach[c][v | x] = true;
            out.push_back(reach[k]);
        }
        return out;
    }
};
