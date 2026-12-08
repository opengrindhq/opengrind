#include <vector>
using namespace std;

class Solution {
public:
    vector<int> strictRunAlerts(vector<int>& temps) {
        vector<int> alerts;
        int run = 1;
        for (int i = 1; i < (int)temps.size(); i++) {
            if (temps[i] > temps[i - 1]) run++;
            else run = 1;
            if (run >= 5) alerts.push_back(i);
        }
        return alerts;
    }
};
