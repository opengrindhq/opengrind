#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> shiftTimeline(vector<string>& names, vector<int>& starts, vector<int>& ends) {
        map<int, vector<pair<string, int>>> changes;
        for (size_t i = 0; i < names.size(); i++) {
            changes[starts[i]].push_back(make_pair(names[i], 1));
            changes[ends[i]].push_back(make_pair(names[i], -1));
        }
        vector<int> times;
        for (auto& kv : changes) times.push_back(kv.first);
        map<string, int> active;
        vector<string> out;
        for (size_t idx = 0; idx < times.size(); idx++) {
            int t = times[idx];
            vector<pair<string, int>>& moves = changes[t];
            for (auto& p : moves) {
                active[p.first] += p.second;
                if (active[p.first] == 0) active.erase(p.first);
            }
            if (idx + 1 < times.size() && !active.empty()) {
                int nxt = times[idx + 1];
                string line = to_string(t) + ' ' + to_string(nxt) + ' ';
                bool first = true;
                for (auto& kv : active) {
                    for (int c = 0; c < kv.second; c++) {
                        if (!first) line += ',';
                        line += kv.first;
                        first = false;
                    }
                }
                out.push_back(line);
            }
        }
        return out;
    }
};
