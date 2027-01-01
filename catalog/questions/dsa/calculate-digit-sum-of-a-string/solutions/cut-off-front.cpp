#include <string>
using namespace std;

class Solution {
public:
    string digitSum(string s, int k) {
        while ((int)s.size() > k) {
            string joined;
            string rest = s;
            while (!rest.empty()) {
                string chunk = rest.substr(0, k);
                rest = (int)rest.size() > k ? rest.substr(k) : "";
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
