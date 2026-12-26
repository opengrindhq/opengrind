#include <string>
using namespace std;

class Solution {
public:
    int divisorSubstrings(int num, int k) {
        string digits = to_string(num);
        int count = 0;
        for (int start = 0; start + k <= (int)digits.size(); start++) {
            int piece = stoi(digits.substr(start, k));
            if (piece != 0) {
                int remainder = num % piece;
                if (remainder == 0) {
                    count++;
                }
            }
        }
        return count;
    }
};
