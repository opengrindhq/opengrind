#include <algorithm>
#include <functional>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string balancedRearrangement(string s, int k) {
        string letters = s;
        sort(letters.begin(), letters.end());
        letters.erase(unique(letters.begin(), letters.end()), letters.end());
        int n = letters.size();
        vector<int> start(n);
        for (int i = 0; i < n; i++) start[i] = count(s.begin(), s.end(), letters[i]);
        map<vector<int>, bool> memo;
        function<bool(vector<int>&)> feasible = [&](vector<int>& state) -> bool {
            auto known = memo.find(state);
            if (known != memo.end()) return known->second;
            int hi = *max_element(state.begin(), state.end());
            int lo = *min_element(state.begin(), state.end());
            bool ok = false;
            if (hi - lo > k) {
                ok = false;
            } else if (hi == 0) {
                ok = true;
            } else {
                for (int i = 0; i < n && !ok; i++) {
                    if (state[i] > 0) {
                        state[i]--;
                        ok = feasible(state);
                        state[i]++;
                    }
                }
            }
            memo[state] = ok;
            return ok;
        };
        if (!feasible(start)) return "-1";
        string out;
        vector<int> state = start;
        for (size_t step = 0; step < s.size(); step++) {
            for (int i = 0; i < n; i++) {
                if (state[i] > 0) {
                    state[i]--;
                    if (feasible(state)) {
                        out += letters[i];
                        break;
                    }
                    state[i]++;
                }
            }
        }
        return out;
    }
};
