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
        // a's last reading can be anything, so only the first m are compared.
        int m = (int)a.size() - 1;
        for (int k = 0; k <= m; k++) {
            // Drop b[k] and compare what is left with a.
            int x = 0;
            while (x < m) {
                int kept = x < k ? b[x] : b[x + 1];
                if (a[x] != kept) break;
                x++;
            }
            bool works = x == m;
            if (works) return true;
        }
        return false;
    }
};
