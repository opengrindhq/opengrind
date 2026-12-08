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
        // Map from the first improvement while the table keeps each digit the same or larger.
        for (int i = start; i < n; i++) {
            int d = num[i] - '0';
            if (change[d] < d) {
                break;
            }
            num[i] = '0' + change[d];
        }
        return num;
    }
};
