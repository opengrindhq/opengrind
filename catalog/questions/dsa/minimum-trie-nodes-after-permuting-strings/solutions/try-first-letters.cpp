#include <algorithm>
#include <map>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    map<vector<string>, int> memo;

    // The fewest nodes below one node. Each entry of state is the sorted letters
    // one word still has to place there.
    int best(const vector<string>& state) {
        auto found = memo.find(state);
        if (found != memo.end()) return found->second;
        int n = state.size();
        vector<vector<char>> choices(n);
        for (int i = 0; i < n; i++) {
            set<char> letters(state[i].begin(), state[i].end());
            choices[i] = vector<char>(letters.begin(), letters.end());
        }
        vector<int> pick(n, 0);
        while (true) {
            map<char, vector<string>> groups;
            for (int i = 0; i < n; i++) {
                char c = choices[i][pick[i]];
                string left = state[i];
                left.erase(left.find(c), 1);
                vector<string>& rest = groups[c];
                if (!left.empty()) rest.push_back(left);
            }
            // One node for each group, and under it the best its leftovers can do.
            int total = 0;
            for (auto& entry : groups) {
                vector<string>& rest = entry.second;
                sort(rest.begin(), rest.end());
                int below = rest.empty() ? 0 : best(rest);
                total += 1 + below;
            }
            found = memo.find(state);
            int kept = found == memo.end() ? total : found->second;
            memo[state] = min(kept, total);
            int k = n - 1;
            while (k >= 0) {
                pick[k]++;
                if (pick[k] < (int)choices[k].size()) break;
                pick[k] = 0;
                k--;
            }
            if (k < 0) break;
        }
        return memo[state];
    }

    int minTrieNodes(vector<string>& words) {
        vector<string> state = words;
        for (string& w : state) sort(w.begin(), w.end());
        sort(state.begin(), state.end());
        return 1 + best(state);
    }
};
