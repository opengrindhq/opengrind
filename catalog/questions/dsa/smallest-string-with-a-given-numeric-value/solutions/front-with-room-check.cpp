#include <string>
using namespace std;

class Solution {
public:
    string getSmallestString(int n, int k) {
        string result;
        int remaining = k;
        for (int position = 0; position < n; position++) {
            // The later letters can hold any total from left (all 'a') to most (all 'z').
            int left = n - position - 1;
            int most = 26 * left;
            // Take the smallest letter that leaves a total they can hold.
            for (int code = 1; code <= 26; code++) {
                int rest = remaining - code;
                if (left <= rest && rest <= most) {
                    result.push_back(char('a' + code - 1));
                    remaining = rest;
                    break;
                }
            }
        }
        return result;
    }
};
