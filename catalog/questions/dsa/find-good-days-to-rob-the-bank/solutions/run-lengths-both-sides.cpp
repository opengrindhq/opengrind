#include <vector>
using namespace std;

class Solution {
public:
    vector<int> goodDaysToRobBank(vector<int>& security, int time) {
        int n = security.size();
        vector<int> falling(n, 0), rising(n, 0);
        // falling[i]: how many steps ending at day i never rise.
        for (int i = 1; i < n; i++) {
            if (security[i - 1] >= security[i]) falling[i] = falling[i - 1] + 1;
        }
        // rising[i]: how many steps starting at day i never fall.
        for (int i = n - 2; i >= 0; i--) {
            if (security[i] <= security[i + 1]) rising[i] = rising[i + 1] + 1;
        }
        vector<int> days;
        for (int i = 0; i < n; i++) {
            if (falling[i] >= time && rising[i] >= time) days.push_back(i);
        }
        return days;
    }
};
