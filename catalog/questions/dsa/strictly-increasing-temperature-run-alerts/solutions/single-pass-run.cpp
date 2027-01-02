#include <vector>
using namespace std;

class Solution {
public:
    vector<int> strictRunAlerts(vector<int>& temps) {
        vector<int> alerts;
        int run = 1;
        for (int i = 1; i < (int)temps.size(); i++) {
            int before = temps[i - 1];
            if (temps[i] > before) run++;
            else run = 1;
            if (run >= 5) alerts.push_back(i);
        }
        return alerts;
    }
};
