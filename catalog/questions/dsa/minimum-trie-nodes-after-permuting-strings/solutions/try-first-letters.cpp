#include <algorithm>
#include <climits>
#include <map>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    map<vector<string>, int> memo;

    int best(const vector<string>& state) {
        if (state.empty()) return 0;
        auto found = memo.find(state);
        if (found != memo.end()) return found->second;
        int n = state.size();
        vector<vector<char>> choices(n);
        for (int i = 0; i < n; i++) {
            set<char> letters(state[i].begin(), state[i].end());
            choices[i] = vector<char>(letters.begin(), letters.end());
        }
        vector<int> pick(n, 0);
        int result = INT_MAX;
        while (true) {
            map<char, vector<string>> groups;
            for (int i = 0; i < n; i++) {
                char c = choices[i][pick[i]];
                string rest = state[i];
                rest.erase(rest.find(c), 1);
                vector<string>& members = groups[c];
                if (!rest.empty()) members.push_back(rest);
            }
            int total = 0;
            for (auto& entry : groups) {
                vector<string>& members = entry.second;
                sort(members.begin(), members.end());
                total += 1 + best(members);
            }
            result = min(result, total);
            int k = n - 1;
            while (k >= 0) {
                pick[k]++;
                if (pick[k] < (int)choices[k].size()) break;
                pick[k] = 0;
                k--;
            }
            if (k < 0) break;
        }
        memo[state] = result;
        return result;
    }

    int minTrieNodes(vector<string>& words) {
        vector<string> state = words;
        for (string& w : state) sort(w.begin(), w.end());
        sort(state.begin(), state.end());
        return 1 + best(state);
    }
};
