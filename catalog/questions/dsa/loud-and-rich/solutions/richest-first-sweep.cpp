#include <vector>
using namespace std;

class Solution {
public:
    vector<int> loudAndRich(vector<vector<int>>& richer, vector<int>& quiet) {
        int n = quiet.size();
        vector<vector<int>> below(n);
        vector<int> waiting(n, 0);
        for (auto& pair : richer) {
            below[pair[0]].push_back(pair[1]);
            waiting[pair[1]]++;
        }
        vector<int> answer(n);
        for (int i = 0; i < n; i++) answer[i] = i; // the quietest person found so far
        // A person is ready once every richer person above them has been processed.
        vector<int> ready;
        for (int i = 0; i < n; i++) {
            if (waiting[i] == 0) ready.push_back(i);
        }
        for (size_t head = 0; head < ready.size(); head++) {
            int a = ready[head];
            int name = answer[a]; // final, since everyone above a has been processed
            for (int b : below[a]) {
                int held = answer[b];
                if (quiet[name] < quiet[held]) answer[b] = name;
                if (--waiting[b] == 0) ready.push_back(b);
            }
        }
        return answer;
    }
};
