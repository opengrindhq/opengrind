#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isSortable(string s) {
        int n = s.size();
        for (int p = 0; p <= n; p++) {
            vector<int> removed;
            for (int i = 0; i < n; i++)
                if ((i < p && s[i] == '0') || (i >= p && s[i] == '1')) removed.push_back(i);
            bool works = true;
            for (int k = 0; k + 1 < (int)removed.size(); k++)
                if (removed[k + 1] - removed[k] == 1) works = false;
            if (works) return true;
        }
        return false;
    }
};
