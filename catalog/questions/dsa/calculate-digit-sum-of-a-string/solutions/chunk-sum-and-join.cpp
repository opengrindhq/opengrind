#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string digitSum(string s, int k) {
        while ((int)s.size() > k) {
            string next;
            for (int start = 0; start < (int)s.size(); start += k) {
                int end = min((int)s.size(), start + k);
                int total = 0;
                for (int i = start; i < end; i++) {
                    total += s[i] - '0';
                }
                next += to_string(total);
            }
            s = next;
        }
        return s;
    }
};
