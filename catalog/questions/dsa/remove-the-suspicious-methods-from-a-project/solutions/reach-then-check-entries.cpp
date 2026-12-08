#include <vector>
using namespace std;

class Solution {
public:
    vector<int> remainingMethods(int n, int k, vector<vector<int>>& invocations) {
        vector<vector<int>> callees(n);
        for (auto& call : invocations) callees[call[0]].push_back(call[1]);
        vector<bool> suspicious(n, false);
        suspicious[k] = true;
        vector<int> pending = {k};
        while (!pending.empty()) {
            int method = pending.back();
            pending.pop_back();
            for (int callee : callees[method]) {
                if (!suspicious[callee]) {
                    suspicious[callee] = true;
                    pending.push_back(callee);
                }
            }
        }
        for (auto& call : invocations) {
            if (suspicious[call[1]] && !suspicious[call[0]]) {
                vector<int> all(n);
                for (int i = 0; i < n; i++) all[i] = i;
                return all;
            }
        }
        vector<int> rest;
        for (int m = 0; m < n; m++) {
            if (!suspicious[m]) rest.push_back(m);
        }
        return rest;
    }
};
