#include <algorithm>
#include <climits>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
    // options[i]: what value i can become, as (halvings used, subtractions used, the value left).
    vector<vector<tuple<int, int, int>>> options;
    vector<int> after;
    int op1, op2;
    long long best;

    void choose(int i, int a, int b) {
        // Values before i are decided, with a halvings and b subtractions used on them.
        if (i == (int)options.size()) {
            long long total = 0;
            for (int value : after) total += value;
            best = min(best, total);
            return;
        }
        for (auto [halvings, subtractions, value] : options[i]) {
            if (a + halvings <= op1 && b + subtractions <= op2) {
                after[i] = value;
                choose(i + 1, a + halvings, b + subtractions);
            }
        }
    }

public:
    int minArraySum(vector<int>& nums, int k, int op1, int op2) {
        this->op1 = op1;
        this->op2 = op2;
        options.clear();
        for (int x : nums) {
            int half = (x + 1) / 2;
            vector<tuple<int, int, int>> results = {{0, 0, x}, {1, 0, half}};
            vector<int> both;
            if (x >= k) {
                int lower = x - k;
                results.push_back({0, 1, lower});
                both.push_back((lower + 1) / 2);
            }
            if (half >= k) both.push_back(half - k);
            if (!both.empty()) results.push_back({1, 1, *min_element(both.begin(), both.end())});
            options.push_back(results);
        }

        best = LLONG_MAX;
        after = nums;
        choose(0, 0, 0);
        return (int)best;
    }
};
