#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string reverseStr(string s, int k) {
        for (size_t start = 0; start < s.size(); start += 2 * k) {
            size_t left = start;
            size_t right = min(start + k, s.size()) - 1;
            while (left < right) {
                swap(s[left], s[right]);
                left++;
                right--;
            }
        }
        return s;
    }
};
