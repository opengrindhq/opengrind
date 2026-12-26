#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestNumber(string pattern) {
        this->pattern = pattern;
        n = (int)pattern.size() + 1;
        used.assign(n + 1, false);
        chosen.clear();
        place(0);
        string out;
        for (int d : chosen) out += char('0' + d);
        return out;
    }

private:
    string pattern;
    int n = 0;
    vector<bool> used;
    vector<int> chosen;

    bool place(int pos) {
        if (pos == n) return true;
        for (int d = 1; d <= n; d++) {
            if (used[d]) continue;
            if (pos > 0) {
                int last = chosen.back();
                if (pattern[pos - 1] == 'I' && !(last < d)) continue;
                if (pattern[pos - 1] == 'D' && !(last > d)) continue;
            }
            used[d] = true;
            chosen.push_back(d);
            if (place(pos + 1)) return true;
            chosen.pop_back();
            used[d] = false;
        }
        return false;
    }
};
