#include <vector>
using namespace std;

class Solution {
public:
    int faultySensor(vector<int>& sensor1, vector<int>& sensor2) {
        bool one = canBeFaulty(sensor1, sensor2);
        bool two = canBeFaulty(sensor2, sensor1);
        if (one && !two) return 1;
        if (two && !one) return 2;
        return -1;
    }

private:
    static bool canBeFaulty(const vector<int>& a, const vector<int>& b) {
        int n = (int)a.size();
        int first = n;
        for (int i = 0; i < n; i++) {
            if (a[i] != b[i]) {
                first = i;
                break;
            }
        }
        int t = n - 1;
        while (t > 0 && a[t - 1] == b[t]) t--;
        return t <= first;
    }
};
