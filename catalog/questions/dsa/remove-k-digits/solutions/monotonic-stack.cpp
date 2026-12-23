#include <string>
using namespace std;

class Solution {
public:
    string removeKdigits(string num, int k) {
        string kept;
        for (char digit : num) {
            while (k > 0 && !kept.empty() && kept.back() > digit) {
                kept.pop_back();
                --k;
            }
            kept.push_back(digit);
        }
        int keep = (int)kept.size() - k;
        int start = 0;
        while (start < keep && kept[start] == '0') ++start;
        string smallest = kept.substr(start, keep - start);
        return smallest.empty() ? "0" : smallest;
    }
};
