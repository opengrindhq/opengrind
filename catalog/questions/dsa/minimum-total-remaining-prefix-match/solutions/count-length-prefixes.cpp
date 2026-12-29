#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string bestPrefix(vector<string>& strings) {
        int n = strings.size();
        unordered_map<string, int> counts;
        for (const string& s : strings) {
            int length = s.size();
            if (length >= n) {
                string prefix = s.substr(0, n);
                counts[prefix]++;
            }
        }
        if (counts.empty()) return string(n, 'a');
        string best;
        int most = 0;
        for (const auto& [candidate, count] : counts) {
            int saved = count * n;
            if (saved > most || (saved == most && candidate < best)) {
                best = candidate;
                most = saved;
            }
        }
        return best;
    }
};
