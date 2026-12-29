#include <algorithm>
#include <map>
#include <queue>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minTools(vector<vector<string>>& tools, string source, string target) {
        if (source == target) return {};
        map<string, vector<int>> holders;
        for (int i = 0; i < (int)tools.size(); i++)
            for (const string& fmt : tools[i]) holders[fmt].push_back(i);
        // For each format reached: the format before it and the tool that reached it.
        map<string, pair<string, int>> reached;
        set<string> known = {source};
        vector<bool> used(tools.size(), false);
        queue<string> q;
        q.push(source);
        while (!q.empty()) {
            string cur = q.front();
            q.pop();
            for (int i : holders[cur]) {
                if (used[i]) continue;
                used[i] = true;
                for (const string& nxt : tools[i]) {
                    if (!known.count(nxt)) {
                        known.insert(nxt);
                        reached[nxt] = {cur, i};
                        q.push(nxt);
                    }
                }
            }
        }
        vector<int> path;
        string fmt = target;
        while (reached.count(fmt)) {
            path.push_back(reached[fmt].second);
            fmt = reached[fmt].first;
        }
        reverse(path.begin(), path.end());
        return path;
    }
};
