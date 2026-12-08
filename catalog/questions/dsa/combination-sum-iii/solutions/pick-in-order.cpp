#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> combinationSum3(int k, int n) {
        vector<vector<int>> result;
        vector<int> chosen;
        extend(k, n, 1, chosen, result);
        return result;
    }

private:
    void extend(int k, int remaining, int start, vector<int>& chosen, vector<vector<int>>& result) {
        if ((int)chosen.size() == k) {
            if (remaining == 0) result.push_back(chosen);
            return;
        }
        for (int digit = start; digit <= 9 && digit <= remaining; digit++) {
            chosen.push_back(digit);
            extend(k, remaining - digit, digit + 1, chosen, result);
            chosen.pop_back();
        }
    }
};
