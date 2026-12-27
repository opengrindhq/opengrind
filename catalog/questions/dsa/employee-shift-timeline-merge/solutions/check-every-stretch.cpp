#include <algorithm>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> shiftTimeline(vector<string>& names, vector<int>& starts, vector<int>& ends) {
        set<int> breaks(starts.begin(), starts.end());
        breaks.insert(ends.begin(), ends.end());
        vector<int> times(breaks.begin(), breaks.end());
        vector<string> out;
        for (size_t idx = 0; idx + 1 < times.size(); idx++) {
            int t = times[idx];
            int nxt = times[idx + 1];
            vector<int> covering;
            for (size_t i = 0; i < names.size(); i++) {
                if (starts[i] <= t && nxt <= ends[i]) covering.push_back(i);
            }
            if (!covering.empty()) {
                vector<string> working;
                for (int i : covering) working.push_back(names[i]);
                sort(working.begin(), working.end());
                string line = to_string(t) + ' ' + to_string(nxt) + ' ';
                for (size_t w = 0; w < working.size(); w++) {
                    if (w > 0) line += ',';
                    line += working[w];
                }
                out.push_back(line);
            }
        }
        return out;
    }
};
