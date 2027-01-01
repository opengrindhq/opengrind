#include <string>
using namespace std;

class Solution {
public:
    string digitSum(string s, int k) {
        while ((int)s.size() > k) {
            string joined;
            for (int start = 0; start < (int)s.size(); start += k) {
                string chunk = s.substr(start, k);
                int total = 0;
                for (char digit : chunk) {
                    total += digit - '0';
                }
                joined += to_string(total);
            }
            s = joined;
        }
        return s;
    }
};
