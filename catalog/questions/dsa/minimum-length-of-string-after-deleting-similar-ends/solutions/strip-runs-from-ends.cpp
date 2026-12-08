#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minimumLength(string s) {
        int left = 0, right = (int)s.size() - 1;
        while (left < right && s[left] == s[right]) {
            char mark = s[left];
            while (left <= right && s[left] == mark) left++;
            while (left <= right && s[right] == mark) right--;
        }
        return max(0, right - left + 1);
    }
};
