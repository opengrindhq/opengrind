#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string maximumNumber(string num, vector<int>& change) {
        int n = num.size();
        int start = 0;
        while (start < n && change[num[start] - '0'] <= num[start] - '0') {
            start++;
        }
        // Map from start on, and stop before the first digit that would drop.
        for (int i = start; i < n; i++) {
            int d = num[i] - '0';
            int mapped = change[d];
            if (mapped < d) {
                break;
            }
            num[i] = '0' + mapped;
        }
        return num;
    }
};
