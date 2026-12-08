#include <algorithm>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string bestPrefix(vector<string>& strings) {
        int n = strings.size();
        map<string, int> counts;
        for (const string& s : strings) {
            if ((int)s.size() >= n) counts[s.substr(0, n)]++;
        }
        if (counts.empty()) return string(n, 'a');
        int best = 0;
        for (const auto& kv : counts) best = max(best, kv.second);
        for (const auto& kv : counts) {
            if (kv.second == best) return kv.first;
        }
        return string();
    }
};
